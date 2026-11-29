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

[Download cumulative
