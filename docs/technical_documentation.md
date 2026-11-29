# The Scarlet Monster — Technical Documentation

**Project:** Unity ML-Agents Reinforcement Learning in a Horror-Inspired Pursuit Environment  
**Framework:** Unity ML-Agents  
**Learning Algorithm:** Proximal Policy Optimization (PPO)  
**Programming Languages:** C# and Python  
**Status:** Trained agent implementation with documented training experiments. Independent behavioral evaluation remains pending.

---

## 1. Project Objective

This project investigates how a reinforcement learning (RL) agent can learn goal-directed navigation while avoiding a pursuing enemy in a horror-inspired 3D environment.

The autonomous agent controls a cheerleader whose objective is to reach a designated destination while avoiding obstacles and escaping a monster that continuously pursues her.

Unlike traditional game characters controlled through predefined movement sequences, the agent uses a neural network trained through reinforcement learning to determine its actions based on environmental observations.

The project combines autonomous navigation, environmental perception, reward shaping, and game development to explore intelligent decision-making in dynamic environments.

The primary technical objectives are:

- Develop a three-dimensional environment in Unity for reinforcement learning experiments.
- Implement an autonomous agent capable of perceiving its surroundings.
- Train a movement policy using Proximal Policy Optimization (PPO).
- Design a reward function that encourages goal-directed navigation and threat avoidance.
- Incorporate a pursuing enemy using Unity's navigation system.
- Analyze training behavior through cumulative rewards and episode duration.
- Investigate how different training configurations influence learned behavior.

The project also explores how reinforcement learning can be presented through cinematic storytelling, making technical concepts more accessible to a broader audience.

Although training results demonstrate improvements in cumulative reward, a systematic evaluation is still required to establish the agent's goal-completion and survival rates.

---

## 2. Environment and Episode Setup

The environment consists of a three-dimensional navigation area containing three primary elements:

1. **Autonomous Agent:** A cheerleader controlled by a neural network trained through reinforcement learning.
2. **The Scarlet Monster:** A pursuing enemy controlled by Unity's navigation system.
3. **Goal:** A destination the agent must reach to complete an episode successfully.

The agent is implemented through the `HorrorAgent` class, which inherits from `Unity.MLAgents.Agent`.

### Environment Dimensions

The environment uses an X–Z coordinate range extending from −20 to 20 Unity units along each axis.

This produces a nominal navigation area of 40 × 40 Unity units.

At the beginning of each episode, the agent, monster, and goal are assigned randomized positions.

The initialization procedure attempts to maintain a minimum separation of 10 Unity units between each pair of objects.

To reduce invalid spawn positions, the implementation uses `Physics.CheckSphere()` with a configurable obstacle layer mask and a default sphere-check radius of 1.2 units.

The placement procedure has two implementation limitations:

- The random position generator returns a fallback position after 200 unsuccessful attempts.
- The separation-validation loop stops after 500 attempts, even if the desired separation has not been achieved.

Consequently, the intended spawning constraints are not guaranteed in every possible episode.

### Episode Termination

An episode terminates when one of the following conditions occurs:

- The agent reaches a distance of less than 2.5 units from the goal.
- The agent approaches within 1.2 units of the monster.
- The agent physically collides with an object tagged `Monster`.

Additional termination conditions may exist through Unity's scene configuration, such as a maximum episode step limit, but these have not been independently verified.

### 2.1 Enemy Behavior and Navigation

The Scarlet Monster is implemented as a rule-based pursuing enemy using Unity's NavMesh navigation system.

Unlike the autonomous agent, which learns its movement policy through reinforcement learning, the monster follows a predefined pursuit behavior implemented in C#.

The enemy is controlled by the `MonsterChase` script, which retrieves a `NavMeshAgent` component during initialization.

During each frame, the script updates the monster's navigation destination to match the current position of the autonomous agent.

The `NavMeshAgent` component handles navigation across the configured walkable environment.

This architecture incorporates two distinct control systems:

- **Learning-based agent:** Uses a neural network trained through PPO to select movement actions based on environmental observations.
- **Rule-based enemy:** Uses Unity's NavMesh navigation system to continuously pursue the agent.

This combination creates a dynamic navigation challenge in which the learning-based agent must reach its objective while avoiding a moving threat.

The monster does not use reinforcement learning or modify its pursuit strategy through training.

Its pursuit behavior is deterministic at the script level, although the resulting movement depends on the environment, navigation mesh, and target position.

**Source code:** [MonsterChase.cs](../src/MonsterChase.cs)

---

## 3. Agent Observations and Actions

The agent uses a combination of manually defined vector observations and ray-based environmental perception.

### 3.1 Vector Observations

The `CollectObservations()` method provides eight scalar observations.

These observations are consistent with the Unity Inspector configuration, which specifies a vector observation space size of eight and one stacked vector.

| Observation | Description |
|---|---|
| 1–2 | Relative X and Z coordinates of the goal |
| 3–4 | Relative X and Z coordinates of the monster |
| 5–6 | Smoothed movement components along X and Z |
| 7 | Distance to the monster divided by 40 |
| 8 | Alignment between the agent's forward direction and the direction toward the goal |

The relative position observations are calculated using the local positions of the corresponding objects.

The monster-distance and goal-orientation observations use world-space coordinates.

This distinction introduces an implementation consideration because local and world coordinates are not necessarily equivalent when objects belong to different transformed hierarchies.

### 3.2 Ray-Based Perception

In addition to the eight manually collected observations, the agent uses Unity's **Ray Perception Sensor 3D**.

The sensor provides spatial information about nearby environmental elements.

Its configuration is summarized below.

| Parameter | Configuration |
|---|---|
| Sensor type | Ray Perception Sensor 3D |
| Detectable tags | Wall, Monster, Goal |
| Rays per direction | 6 |
| Total rays | 13 |
| Maximum ray angle | 90° per side |
| Sphere cast radius | 0.3 |
| Ray length | 8 |
| Stacked raycasts | 1 |
| Start vertical offset | 0 |
| End vertical offset | 0 |
| Ray layer mask | Default, TransparentFX, Water, UI |

The sensor distributes 13 rays across a 180° field of perception.

These rays provide information about detectable objects located within the sensor's configured range and layers.

This mechanism enables the neural network to receive information about nearby obstacles, the monster, and the goal.

The ray-based observations complement the agent's vector observations.

The exact combined observation size has not been independently verified against the installed ML-Agents version and exported model metadata.

### 3.3 Action Space and Locomotion

The agent uses a continuous action space consisting of two values.

| Action | Function |
|---|---|
| Continuous Action 0 | Movement along the X axis |
| Continuous Action 1 | Movement along the Z axis |

Each action is constrained to the interval [−1, 1].

The implementation normalizes the movement vector when its magnitude exceeds one.

Small movement commands with a magnitude below 0.15 are discarded.

Movement smoothing is implemented using `Vector3.Lerp()` with a configurable smoothing factor.

The agent moves through Unity's physics system using `Rigidbody.MovePosition()`.

Its orientation is adjusted toward the movement direction using `Rigidbody.MoveRotation()` and quaternion interpolation.

The default movement configuration includes:

| Parameter | Value |
|---|---:|
| Movement speed | 4 |
| Action smoothing factor | 0.15 |
| Minimum movement magnitude | 0.15 |

The implementation also includes a `Heuristic()` method that maps keyboard inputs to the continuous action space.

This enables manual control when Unity ML-Agents is configured to use heuristic actions.

**Source code:** [HorrorAgent.cs](../src/HorrorAgent.cs)

---

## 4. Reward Design

The agent uses a reward-shaping strategy combining terminal rewards and intermediate behavioral feedback.

The primary objective is to encourage the agent to approach the goal while avoiding the monster, obstacles, and undesirable movement patterns.

### 4.1 Terminal Rewards

| Condition | Reward |
|---|---:|
| Reaching the goal | +1.0 |
| Collision with the monster | −1.0 |
| Approaching within 1.2 units of the monster | −1.0 |

Each terminal condition also triggers `EndEpisode()`.

### 4.2 Navigation Rewards

| Condition | Reward |
|---|---:|
| Moving closer to the goal | +0.03 |
| Not moving closer to the goal | −0.003 |
| Facing the goal while more than 6 units from the monster | +0.002 |
| Base penalty per action | −0.001 |

These rewards encourage progress toward the destination while introducing a small cost for each decision.

### 4.3 Monster Avoidance Rewards

| Condition | Reward |
|---|---:|
| Moving farther from the monster when within 6 units | +0.02 |
| Not increasing separation when within 6 units | −0.02 |
| Monster distance below 4 units | −0.03 |
| Monster distance below 2.5 units | −0.08 |

These intermediate rewards and penalties encourage the agent to maintain distance from the pursuing enemy.

Multiple conditions may apply during the same action, causing their rewards or penalties to accumulate.

### 4.4 Obstacle and Movement Penalties

| Condition | Reward |
|---|---:|
| Initial collision with a wall | −0.03 |
| Continued contact with a wall | −0.002 per collision-stay callback |
| Continued wall contact while the monster is within 6 units | Additional −0.02 per callback |
| Movement below 0.03 units between sampled positions | −0.001 |
| Remaining stuck for more than one second | −0.05 per subsequent action while the condition persists |

The implementation tracks the agent's position to identify periods of limited movement.

These penalties discourage prolonged inactivity and repeated interaction with obstacles.

### 4.5 Environmental Boundary Rewards

| Condition | Reward |
|---|---:|
| Approaching the outer boundaries | Up to −0.01 |
| Entering an outer corner region where both absolute X and Z exceed 18.5 | −0.05 |
| Remaining in the central region where both absolute X and Z are below 14 | +0.001 |
| Moving outside the nominal environment limits | −0.2 |

These conditions encourage the agent to remain within favorable regions of the environment.

However, the central-region reward introduces a possible tradeoff: the agent may receive positive feedback for occupying the central area even when this behavior does not directly advance the objective.

### 4.6 Reward Design Considerations

The reward system was designed to provide frequent feedback during training.

However, several limitations must be considered when interpreting the resulting learning curves.

First, multiple reward conditions may activate during a single action, meaning cumulative reward depends on both terminal outcomes and intermediate movement behavior.

Second, the reward for approaching the goal is fixed at +0.03 whenever the measured distance decreases, regardless of the magnitude of that decrease.

Third, some distance calculations occur immediately after invoking `Rigidbody.MovePosition()`. Their effective behavior depends on Unity's physics update sequence and should be verified experimentally.

Finally, positive cumulative reward changes do not independently demonstrate successful monster avoidance or goal completion.

---

## 5. PPO Training Configuration

The autonomous agent was trained using **Proximal Policy Optimization (PPO)** through Unity ML-Agents.

PPO is a policy-gradient reinforcement learning algorithm that updates a policy while constraining the magnitude of policy changes during optimization.

The recovered configuration file specifies the following parameters.

### 5.1 Hyperparameters

| Parameter | Value |
|---|---:|
| Trainer type | PPO |
| Batch size | 64 |
| Buffer size | 2,048 |
| Learning rate | 0.0003 |
| Entropy coefficient (Beta) | 0.0005 |
| PPO clipping parameter (Epsilon) | 0.2 |
| GAE Lambda | 0.95 |
| Optimization epochs | 3 |
| Observation normalization | False |
| Hidden units per layer | 128 |
| Hidden layers | 2 |
| Extrinsic discount factor (Gamma) | 0.99 |
| Extrinsic reward strength | 1.0 |
| Maximum training steps | 200,000 |
| Time horizon | 64 |
| Summary frequency | 10,000 |

### 5.2 Neural Network Architecture

The recovered configuration defines a neural network with two hidden layers containing 128 units each.

The network is trained to generate movement actions based on the observations received from the environment.

The policy receives environmental information through the agent's manually defined vector observations and the configured ray perception sensor.

Its output controls the agent's two continuous movement actions.

### 5.3 Training Experiments

Multiple training experiments were conducted during development.

The available records include experiments lasting approximately 10,000 to 1,000,000 steps.

The recovered `horror_config.yaml` specifies a maximum of 200,000 steps.

However, this configuration should not be assumed to describe every historical training run.

Different experiments may have used different reward functions, sensor configurations, agent implementations, or training parameters.

The currently assigned model in Unity is `Exp_200000`.

Its exact relationship to the recorded TensorBoard experiments has not been independently established.

**Training configuration:** [horror_config.yaml](../training/horror_config.yaml)

---

## 6. Historical Training Evidence

Training metrics were recorded using TensorBoard during the development process.

The recovered records include multiple experiments conducted with Unity ML-Agents.

### 6.1 Historical Experiments

The following table summarizes the approximate final values visible in the recovered TensorBoard screenshots.

| Experiment | Approximate Training Steps | Recorded Final Cumulative Reward |
|---|---:|---:|
| experiencia_01 | 1,000,000 | −7.270 |
| horror_run1 | 10,000 | −10.768 |
| horror_run_01 | 200,000 | −0.310 |
| horror_run_02 | 200,000 | −54.500 |
| horror_run_03 | 200,000 | −0.875 |
| horror_run_04 | 500,000 | −19.910 |
| horror_run_05 | 500,000 | −3.058 |
| horror_run_06 | 500,000 | −32.140 |

These values represent training metrics rather than independent measurements of goal completion or survival.

Because the experiments may have used different reward functions or environment configurations, their cumulative rewards cannot be used directly to rank the resulting models.

### 6.2 Selected Experiment: horror_run_01

The experiment `horror_run_01` was selected for detailed visualization because its original TensorBoard scalar data were recovered and exported.

The experiment includes approximately 200,000 training steps.

Two metrics were analyzed:

- Environment/Cumulative Reward
- Environment/Episode Length

#### Cumulative Reward

![Cumulative Reward](../results/training_plots/cumulative_reward_horror_run_01.png)

The recorded mean cumulative reward improved from approximately **−2.758 at step 10,000 to −0.310 at step 200,000**.

This represents an absolute increase of approximately 2.448 reward units.

The training curve shows an initial improvement followed by smaller fluctuations during later training stages.

This observation is consistent with the agent learning behaviors that generate higher cumulative rewards under the experiment's reward function.

However, it does not independently establish that the agent consistently reached the goal or avoided capture.

**Source data:** [Cumulative Reward CSV](../results/training_plots/cumulative_reward_horror_run_01.csv)

#### Episode Length

![Episode Length](../results/training_plots/episode_length_horror_run_01.png)

The recorded mean episode length decreased from approximately **35.94 to 24.34 steps**.

This represents a reduction of approximately 32.3%.

Shorter episodes may indicate that terminal conditions were reached more quickly.

However, an episode can terminate through either successful goal completion or monster capture.

Therefore, decreasing episode length cannot independently establish improved navigation or survival performance.

**Source data:** [Episode Length CSV](../results/training_plots/episode_length_horror_run_01.csv)

### 6.3 Interpretation of Training Results

The selected experiment demonstrates measurable improvement in recorded cumulative reward.

However, the available data support a limited conclusion.

**Supported conclusion:** The policy's mean cumulative reward increased during the documented training experiment.

**Not yet established:** The trained policy consistently reaches its objective, avoids capture, or outperforms alternative checkpoints under controlled evaluation conditions.

These distinctions are essential when interpreting reinforcement learning results.

The published curves and CSV files provide reproducible evidence of the recorded training metrics.

---

## 7. Evaluation Still Required

Although multiple training experiments have been conducted, a controlled behavioral evaluation has not yet been completed.

A systematic evaluation is necessary to quantify the performance of the trained policy.

### 7.1 Proposed Evaluation Methodology

A future evaluation should:

1. Select a trained model.
2. Maintain a fixed environment configuration.
3. Use the same observation and action spaces as those expected by the selected model.
4. Execute multiple episodes with randomized starting positions.
5. Record the outcome of each episode.
6. Calculate aggregate performance metrics.

### 7.2 Proposed Performance Metrics

| Metric | Description |
|---|---|
| Goal Completion Rate | Percentage of episodes in which the agent reaches the goal |
| Monster Capture Rate | Percentage of episodes ending in monster capture |
| Mean Episode Duration | Average episode length measured in steps or seconds |
| Mean Cumulative Reward | Average total reward accumulated during evaluation |
| Timeout Rate | Percentage of episodes ending without goal completion or capture, if a maximum episode limit is configured |

A dedicated outcome logger is recommended to distinguish successful episodes from captures and other termination conditions.

These measurements would provide stronger evidence of autonomous navigation performance than cumulative reward alone.

Until such evaluations are completed, claims about consistent survival or the superiority of individual models remain unsupported.

---

## 8. Limitations and Next Steps

### 8.1 Current Limitations

**Historical configuration uncertainty**

The recovered PPO configuration corresponds to a 200,000-step training setup. It has not been established that the same configuration was used across all historical experiments.

**Model provenance**

The model used in the cinematic trailer has not been identified conclusively. The relationship between the currently assigned `Exp_200000` model and the available TensorBoard records also remains unverified.

**Reward comparability**

Historical experiments may have used different reward-shaping strategies. Their cumulative rewards therefore cannot be compared directly without verifying equivalent experimental conditions.

**Coordinate-system assumptions**

The agent implementation combines local and world coordinates. This should be reviewed to ensure consistency across object hierarchies.

**Incomplete behavioral evaluation**

Training curves are available, but systematic measurements of goal completion, monster capture, and survival performance have not yet been produced.

**Unity scene configuration**

The enemy pursuit implementation has been reviewed. However, the Unity Decision Requester configuration and complete scene setup have not yet been independently verified.

### 8.2 Future Development

Future development will focus on:

- Conducting controlled evaluations of trained policies.
- Measuring goal completion and monster capture rates.
- Comparing compatible checkpoints under equivalent conditions.
- Refining reward shaping to improve navigation behavior.
- Investigating alternative perception configurations.
- Introducing additional monsters with different pursuit strategies.
- Studying how changes in environmental dynamics influence learned behavior.

### 8.3 Project Status

The repository currently contains the recovered autonomous agent implementation, the enemy pursuit script, a PPO training configuration, technical documentation, and selected TensorBoard metrics.

These materials document the implementation and training process of a reinforcement learning agent operating in a horror-inspired pursuit environment.

The available evidence supports the existence of a functional RL training workflow and improvements in recorded cumulative reward.

Further controlled evaluation is required to quantify the agent's ability to reach its destination while avoiding capture.

---

## 9. Documentation and Source Files

The main technical resources are organized as follows:

| Resource | Location |
|---|---|
| Autonomous agent implementation | [HorrorAgent.cs](../src/HorrorAgent.cs) |
| Enemy pursuit implementation | [MonsterChase.cs](../src/MonsterChase.cs) |
| PPO training configuration | [horror_config.yaml](../training/horror_config.yaml) |
| Cumulative reward plot | [Cumulative Reward](../results/training_plots/cumulative_reward_horror_run_01.png) |
| Episode length plot | [Episode Length](../results/training_plots/episode_length_horror_run_01.png) |
| Cumulative reward data | [CSV](../results/training_plots/cumulative_reward_horror_run_01.csv) |
| Episode length data | [CSV](../results/training_plots/episode_length_horror_run_01.csv) |

### Documentation Provenance

This document was prepared using:

- The recovered `HorrorAgent.cs` implementation.
- The recovered `MonsterChase.cs` implementation.
- The original PPO configuration file.
- Unity Inspector settings.
- TensorBoard training screenshots.
- Exported TensorBoard scalar data.

The documentation distinguishes verified implementation details, recorded training results, and proposed future evaluations.

Its purpose is to provide a transparent and technically grounded description of the project.
