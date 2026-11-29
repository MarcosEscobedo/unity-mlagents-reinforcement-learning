The Scarlet Monster — Technical Documentation
Project: Unity ML-Agents reinforcement learning in a horror-inspired pursuit environment
Status: Documentation draft based on recovered C# code, Unity Inspector settings, a PPO configuration file, and screenshots of TensorBoard logs. Behavioral evaluation remains pending.
1. Project objective
This project explores whether a reinforcement learning (RL) agent can learn goal-directed navigation while avoiding a pursuing monster in a horror-inspired 3D environment. The controllable character is a cheerleader; the monster serves as a moving threat. The agent's task is to reach a designated goal while avoiding capture and navigating obstacles.

The project combines a cinematic presentation with a technical study of autonomous decision-making. This report documents the recovered implementation and training artifacts; it does not claim that a reliable escape rate has been demonstrated.
2. Environment and episode setup
The C# agent (HorrorAgent, derived from Unity.MLAgents.Agent) references a goal and a monster transform. At the beginning of each episode, the agent, goal, and monster are assigned randomized positions within an X–Z interval of −20 to 20 Unity units. A spherical collision check attempts to avoid spawning inside obstacles, and the initial positions are sampled with a target pairwise separation of at least 10 units.

These are intended constraints rather than absolute guarantees: the spawn-search routine returns (0, 0, 0) after 200 unsuccessful trials, and the separation-resampling loop stops after 500 attempts. The script places the three objects via localPosition; coordinate-frame assumptions should be checked against the Unity hierarchy.

An episode ends in the provided script when the agent reaches within 2.5 units of the goal, when the agent comes within 1.2 units of the monster, or when it physically collides with a GameObject tagged Monster. Other termination conditions, if any, would need to be verified elsewhere in the Unity scene (for example, through a maximum-step setting).

The monster's pursuit logic is implemented outside this script in a referenced MonsterChase component. Its exact behavior cannot be documented without reviewing that file.
3. Agent observations and actions
3.1 Vector observations
The CollectObservations() method contributes eight scalar values, consistent with the Unity Inspector's Vector Observation → Space Size: 8 and Stacked Vectors: 1:
#	Observation	Code-level definition
1–2	Goal relative position	X and Z of goal.localPosition - agent.localPosition
3–4	Monster relative position	X and Z of monster.localPosition - agent.localPosition
5–6	Smoothed movement	X and Z of smoothMovement
7	Monster distance	World-space distance to monster divided by 40
8	Orientation toward goal	Dot product of agent forward direction and normalized world-space goal direction


Some position observations use local coordinates while other calculations use world coordinates. These are equivalent only under suitable hierarchy/transform assumptions, which are not yet verified.
3.2 Ray-based perception
The Unity Inspector shows an enabled Ray Perception Sensor 3D, configured with:
Setting	Observed value
Detectable tags	Wall, Monster, Goal
Rays per direction	6 (13 rays including the central ray)
Maximum ray angle	90° on either side
Sphere cast radius	0.3
Ray length	8
Stacked raycasts	1
Start / end vertical offsets	0 / 0
Ray layer mask	Default, TransparentFX, Water, UI


This sensor provides additional spatial observations alongside the eight manually collected values. Its precise encoded observation size is not asserted here because it has not been checked against the installed ML-Agents version and model metadata.
3.3 Action space and locomotion
The Inspector configures two continuous actions and zero discrete action branches. The two action values are clamped to [-1, 1], interpreted as movement commands along X and Z, normalized if their combined magnitude exceeds 1, and set to zero if the magnitude is below 0.15. Movement is smoothed by Vector3.Lerp (configured actionSmooth = 0.15) and applied through Rigidbody.MovePosition (configured speed = 4). The character turns toward its movement direction using Rigidbody.MoveRotation and spherical interpolation.

The Heuristic() method maps keyboard horizontal and vertical axes to these same two action channels, allowing manual control when heuristic mode is selected.
4. Reward design
The recovered script employs reward shaping: the policy receives both terminal rewards and intermediate signals. The following values are per invocation of their respective code paths, not necessarily per second or per completed episode.
Trigger	Reward
Reaching within 2.5 units of the goal	+1.0 and EndEpisode()
Collision with Monster	−1.0 and EndEpisode()
Coming within 1.2 units of monster	−1.0 and EndEpisode()
Each OnActionReceived call	−0.001
Goal distance decreases during action	+0.03
Otherwise	−0.003
Monster > 6 units away and facing toward goal (dot product > 0.7)	+0.002
Within 6 units of monster and moving farther away	+0.02
Within 6 units of monster and not moving farther away	−0.02
Monster distance < 4 units	−0.03
Monster distance < 2.5 units	−0.08
Collision starts with Wall	−0.03
Continuing contact with Wall	−0.002 per OnCollisionStay call; another −0.02 when monster < 6 units
Negligible motion (< 0.03 units since prior sampled position)	−0.001 per action and accumulated stuck time
Stuck time > 1 second	−0.05 per subsequent action while condition persists
Near outer edges	Up to −0.01 per action, depending on position
In outer corner region (both	X
In central region (both	X
Outside	X


Implementation caveats. Rewards can accumulate from multiple conditions during one decision. In particular, large negative cumulative rewards are possible even when the agent sometimes moves toward its objective. Also, distances immediately after Rigidbody.MovePosition are evaluated in the same action callback; the physics update order should be tested before interpreting them as actual displacement at that instant. The source code contains more than one path to ending an episode; behavior at nearly simultaneous goal/capture conditions should be verified experimentally.
5. PPO training configuration
The recovered file horror_config.yaml specifies the trainer behavior key Horror_Agent and the following settings:
Setting	Value
Trainer	PPO
Batch size	64
Buffer size	2,048
Learning rate	0.0003
Entropy coefficient (beta)	0.0005
PPO clipping (epsilon)	0.2
GAE lambda (lambd)	0.95
Optimization epochs	3
Observation normalization	false
Hidden units per layer	128
Hidden layers	2
Extrinsic discount factor (gamma)	0.99
Extrinsic reward strength	1.0
Maximum training steps	200,000
Time horizon	64
Summary frequency	10,000


This file verifies a 200,000-step training configuration, but the project also contains logs of runs with different recorded durations. The YAML must not be assumed to describe every historical experiment.

The currently assigned Unity Inspector model is Exp_200000, with behavior name Horror_Agent, eight manual vector observations, two continuous actions, and child sensors enabled. Its exact provenance relative to the TensorBoard run folders has not been established.
6. Historical training evidence
TensorBoard screenshots show multiple logged experiments, including horror_run_01 through horror_run_06, experiencia_01, and tiktok_video_01. The screenshots indicate that several runs improved their reported Environment/Cumulative Reward over training steps. Recorded end-point values visible in the screenshots include:
Run label	Approximate plotted last step	Visible last raw reward value
experiencia_01	1,000,000	−7.27
horror_run1	10,000	−10.768
horror_run_01	200,000	−0.310
horror_run_02	200,000	−54.50
horror_run_03	200,000	−0.875
horror_run_04	500,000	−19.91
horror_run_05	500,000	−3.058
horror_run_06	500,000	−32.14


These are training summaries, not independent evaluation results. The training runs may have used different agent scripts, reward functions, sensors, or environment configurations. Consequently, the numerical rewards must not be used to rank the models until those conditions are verified. The tiktok_video_01 screenshot indicates a rising reward curve near 70,000 steps, but the final numeric value is obscured and is omitted.

For horror_run_02, the visible TensorBoard raw reward increased from approximately −189.1 at step 10,000 to −54.5 at step 200,000. This supports an improvement in the training reward as recorded, not a verified survival or goal-completion rate.
Evidence to add to this repository
- Export TensorBoard scalar data and plots with run labels clearly visible.
- Include a representative training-reward figure with its source run ID and step range.
- Link each published model to the run and configuration that generated it, where recoverable.
- Keep raw training event files in an external archive or a properly sized data location if they should not be committed to Git.
7. Evaluation still required
No controlled held-out behavioral evaluation has yet been provided. A reproducible evaluation should fix the scene, agent script, sensors, and termination conditions; then run a stated number of episodes for each compatible model using comparable randomized spawns.

Recommended outcome measurements:
1. Goal completion rate: episodes ending at the goal / evaluated episodes.
2. Monster capture rate: episodes ending in capture / evaluated episodes.
3. Episode duration: steps or seconds to termination, with a clearly stated maximum episode length.
4. Mean cumulative episode reward: useful as a secondary measure, not a substitute for outcome rates.
A scripted outcome logger would be preferable to manual observation. Until such data are collected, claims that the agent consistently survives, reaches the goal, or outperforms other checkpoints are not supported.
8. Limitations and next steps
- Historical configuration uncertainty: the saved YAML is confirmed for a 200,000-step setup, not all runs.
- Model provenance uncertainty: the ONNX file used in the cinematic trailer and its link to the logged runs remain unknown.
- Reward comparability: runs with different shaping rules cannot be ranked by reward alone.
- Coordinate assumptions: local/world coordinate mixing and spawn checks warrant verification.
- Evaluation gap: controlled goal/capture statistics have not yet been produced.
- Monster implementation: MonsterChase.cs and the Unity Decision Requester configuration have not yet been reviewed.
The immediate next step is to add this technical report, the recovered HorrorAgent.cs source, the PPO YAML, and selected training plots to the GitHub repository. A separate evaluation pass can then establish outcome-based performance claims.
Documentation provenance: HorrorAgent.cs was supplied as text in the project conversation; horror_config.yaml was uploaded; Unity Inspector and TensorBoard screenshots were supplied in the same conversation. Numeric results quoted above were read from the visible screenshots and should be checked against exported TensorBoard scalar data before publication as final figures.
