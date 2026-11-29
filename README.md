# Can an AI Survive a Horror Movie?

What happens when you put an AI inside a horror scenario and let the monsters hunt it?

This project uses **Unity and ML-Agents** to train an autonomous agent through reinforcement learning. The agent must navigate the environment, reach its objectives, avoid obstacles, and learn how to survive against different monsters.

The project combines **reinforcement learning, autonomous navigation, environmental perception, and game development** to investigate how intelligent agents learn to make decisions in dynamic environments.

Each monster is intended to introduce a different challenge, requiring the agent to adapt its behavior rather than rely on a single escape strategy.

## The Experiment

The agent begins training without a predefined navigation strategy.

Through repeated interactions with the environment, rewards, penalties, and environmental perception, it learns a policy for reaching its objective while avoiding danger.

The project explores how changes in enemies, environments, perception, and reward functions influence the behavior learned by the agent.

The first implemented scenario features an autonomous agent attempting to reach a target while being pursued by a monster.

## The Monsters

### The Scarlet Monster

The first enemy introduced in the project.

The Scarlet Monster actively pursues the agent through the environment, creating a constant threat while the agent attempts to reach its objective.

The environment introduces a navigation problem in which the agent must balance progress toward its destination with avoiding the pursuing enemy.

The Scarlet Monster uses Unity's NavMesh navigation system to pursue the autonomous agent. Its behavior is implemented through a rule-based C# script that continuously updates the monster's destination based on the agent's position.

Unlike the cheerleader, the monster is not trained through reinforcement learning. It acts as a moving threat that the learning-based agent must avoid while navigating toward its objective.

**Source code:** [MonsterChase.cs](src/MonsterChase.cs)

Additional monsters and survival scenarios are planned, each introducing different behaviors and challenges.

## How the AI Learns

The agent is trained using **Unity ML-Agents** and **Proximal Policy Optimization (PPO)**.

The implementation incorporates:

- Reinforcement learning and policy optimization
- Reward shaping
- Ray Perception Sensor 3D
- Continuous action spaces
- Autonomous navigation
- Obstacle detection and avoidance
- Enemy pursuit behaviors
- Iterative training and parameter tuning

Rather than following a manually programmed escape route, the agent uses a neural network to select movement actions based on observations of its environment.

## Technical Implementation

### Agent Architecture

The autonomous agent is implemented in C# using Unity ML-Agents.

Its architecture includes:

| Component | Implementation |
|---|---|
| Learning algorithm | Proximal Policy Optimization (PPO) |
| Vector observations | 8 |
| Continuous actions | 2 |
| Discrete actions | 0 |
| Additional perception | Ray Perception Sensor 3D |
| Detectable objects | Walls, Monster, Goal |
| Rays | 13 |
| Neural network | 2 hidden layers |
| Hidden units | 128 per layer |

The agent receives information about the relative positions of the target and monster, its movement state, and its orientation toward the target.

A Ray Perception Sensor provides additional information about nearby objects and obstacles.

The policy generates two continuous movement actions controlling navigation along the horizontal axes.

### Reward Function

The reward function encourages the agent to reach its objective while avoiding the monster and environmental obstacles.

Its main components include:

- Positive rewards for approaching the target.
- A terminal reward for reaching the objective.
- Penalties for collisions with walls.
- Penalties for approaching or being captured by the monster.
- Penalties for remaining stationary.
- Additional penalties near environmental boundaries.

This reward-shaping strategy provides intermediate feedback during training.

The implementation also introduces potential tradeoffs between navigation efficiency, obstacle avoidance, and survival.

### Training Configuration

One documented experiment uses the following PPO configuration:

| Hyperparameter | Value |
|---|---:|
| Learning rate | 0.0003 |
| Batch size | 64 |
| Buffer size | 2,048 |
| Hidden units | 128 |
| Hidden layers | 2 |
| Discount factor (Gamma) | 0.99 |
| PPO clipping parameter | 0.2 |
| Training steps | 200,000 |

The project includes additional historical experiments with different training durations and development iterations.

The configuration shown above should not be assumed to represent every historical experiment.

**Source files:**

- [Agent implementation](src/HorrorAgent.cs)
- [Enemy pursuit implementation](src/MonsterChase.cs)
- [PPO training configuration](training/horror_config.yaml)
- [Complete technical documentation](docs/technical_documentation.md)

## Training Results

Multiple training experiments were conducted to investigate the agent's learning behavior.

Training metrics were recorded using TensorBoard.

The following results correspond specifically to the experiment **`horror_run_01`**, which completed approximately 200,000 training steps.

### Cumulative Reward

![Cumulative Reward](results/training_plots/cumulative_reward_horror_run_01.png)

The recorded mean cumulative reward improved from approximately **−2.758 to −0.310** between steps 10,000 and 200,000.

This indicates that the training process produced progressively higher rewards under the experiment's reward function.

The curve shows substantial improvement during the initial stages, followed by smaller fluctuations as training progressed.

[Download cumulative reward data](results/training_plots/cumulative_reward_horror_run_01.csv)

### Episode Length

![Episode Length](results/training_plots/episode_length_horror_run_01.png)

The recorded mean episode length decreased from approximately **35.94 to 24.34 steps** during training.

This indicates that episodes became shorter as training progressed.

However, shorter episodes do not necessarily demonstrate improved survival performance. Episodes may terminate when the agent reaches its objective or encounters the monster.

Therefore, episode length should be interpreted alongside cumulative reward and additional performance metrics.

[Download episode length data](results/training_plots/episode_length_horror_run_01.csv)

### Interpretation and Limitations

The results from `horror_run_01` demonstrate an improvement in recorded cumulative reward during training.

However, these metrics do not independently establish the agent's goal-completion rate or its ability to consistently avoid capture.

Additionally, historical training runs may have used different reward functions or environment configurations, preventing direct comparisons based solely on cumulative reward.

A systematic evaluation measuring goal completion, capture frequency, and episode duration is necessary to quantify the final policy's performance.

## Tech Stack

- **Unity:** Environment development and physics simulation
- **Unity ML-Agents:** Reinforcement learning framework
- **Python:** Training environment
- **PyTorch:** Neural network training through ML-Agents
- **PPO:** Policy optimization algorithm
- **C#:** Agent behavior and environment interaction
- **Ray Perception Sensor 3D:** Environmental perception
- **NavMesh:** Enemy navigation
- **TensorBoard:** Training visualization and analysis

## Project Structure

```text
unity-mlagents-reinforcement-learning/
├── README.md
├── .gitignore
├── docs/
│   └── technical_documentation.md
├── src/
│   ├── HorrorAgent.cs
│   └── MonsterChase.cs
├── training/
│   └── horror_config.yaml
└── results/
    └── training_plots/
        ├── cumulative_reward_horror_run_01.png
        ├── cumulative_reward_horror_run_01.csv
        ├── episode_length_horror_run_01.png
        └── episode_length_horror_run_01.csv
```

## Future Work

Future development will focus on:

- Evaluating trained policies across multiple episodes.
- Measuring goal-completion success and capture rates.
- Comparing compatible models under equivalent evaluation conditions.
- Investigating improvements to the reward function.
- Introducing additional monsters and survival scenarios.
- Exploring how changes in perception and enemy behavior affect learned navigation strategies.

## Why Horror?

Most reinforcement learning environments are built around abstract objectives: reach a target, collect a reward, or avoid an obstacle.

I wanted to turn the same ideas into something more memorable.

Instead of simply asking whether an AI can navigate a map, this project asks:

**Can an AI learn how to survive a horror movie?**

And as new monsters appear, the answer may have to change.
