<div align="center">

# ML-Agent Target Chase

### Reinforcement Learning Agent · Unity · ML-Agents · C#

A Unity 3D reinforcement-learning experiment where an autonomous agent learns to navigate toward a target while avoiding obstacles.

</div>

---

## Overview

ML-Agent Target Chase explores reinforcement learning inside a Unity environment using the **Unity ML-Agents Toolkit**.

The project contains a 3D scene where an agent observes its environment, moves across the X/Z plane, receives rewards for reaching a target, and receives penalties for collisions with obstacles.

The trained policy can then be exported as an ONNX model and used directly inside Unity for inference.

---

## Objective

The learning objective is simple:

```text
Observe Environment
        ↓
Choose Movement
        ↓
Navigate Toward Target
        ↓
Avoid Obstacles
        ↓
Receive Reward / Penalty
        ↓
Improve Policy
```

The agent learns to:

- Locate the target
- Move across the 3D environment
- Navigate around obstacles
- Reach the target efficiently
- Avoid collisions with walls
- Use a trained policy during inference

---

## Environment

The Unity scene contains:

- Autonomous learning agent
- Target object
- Walls and environmental obstacles
- 3D character assets
- Camera system
- Unity physics
- Reinforcement-learning behavior

The agent operates primarily on the **X/Z movement plane**.

---

## Reinforcement Learning Setup

### Observations

The agent can use information related to:

- Its current position
- The target position
- Relative spatial information
- Environment interaction state

### Actions

The learned behavior controls movement across:

```text
X Axis
Z Axis
```

### Rewards

A simplified reward strategy is used:

```text
Reach Target
     ↓
Positive Reward

Hit Wall
     ↓
Negative Reward
```

This reward signal guides the policy toward successful target navigation.

---

## Tech Stack

<p>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/unity/unity-original.svg" width="42" height="42" alt="Unity" />
  &nbsp;&nbsp;
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/csharp/csharp-original.svg" width="42" height="42" alt="C#" />
  &nbsp;&nbsp;
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/python/python-original.svg" width="42" height="42" alt="Python" />
</p>

**Unity 2022.3 · C# · Unity ML-Agents · ONNX · URP**

Additional Unity components include:

- Universal Render Pipeline
- Starter Assets
- Unity physics
- Character and camera systems

---

## Project Structure

Important project files include:

```text
Assets/
│
├── Scripts/
│   ├── MovingToTarget.cs
│   └── MovingToTarget1.cs
│
├── Scenes/
│   └── SampleScene.unity
│
└── Scripts/
    └── My Behavior.onnx
```

### Key Components

`MovingToTarget.cs`

Contains behavior related to the learning agent and target navigation.

`MovingToTarget1.cs`

Contains additional or experimental agent behavior.

`My Behavior.onnx`

Trained neural-network policy used by Unity for inference.

---

## Training Workflow

The ML-Agents workflow follows this general process:

```text
Unity Environment
        │
        ▼
Agent Observations
        │
        ▼
ML-Agents Trainer
        │
        ▼
Policy Optimization
        │
        ▼
Trained Model
        │
        ▼
ONNX Export
        │
        ▼
Unity Inference
```

During training, Unity communicates with the ML-Agents trainer, which updates the agent policy according to the collected rewards and observations.

---

## Running the Project

### Requirements

- Unity `2022.3` or a compatible 2022 LTS release
- Unity ML-Agents package
- Compatible Unity development environment

---

### 1. Clone the repository

```bash
git clone https://github.com/ihebjdey2/Machine-learning-agent-target-chase.git
cd Machine-learning-agent-target-chase
```

---

### 2. Open with Unity

Open the cloned project using **Unity Hub**.

Recommended version:

```text
Unity 2022.3 LTS
```

---

### 3. Open the scene

Open:

```text
Assets/Scenes/SampleScene.unity
```

---

### 4. Run inference

The repository already contains an ONNX policy:

```text
Assets/Scripts/My Behavior.onnx
```

When configured with the appropriate Behavior Parameters component, Unity can use this model to control the trained agent during inference.

---

## Engineering Concepts Demonstrated

This project explores several concepts at the intersection of game development and artificial intelligence:

- Reinforcement learning
- Autonomous agents
- Reward engineering
- Environment observations
- Agent actions
- Policy training
- ONNX inference
- Unity physics
- 3D navigation
- AI behavior inside interactive environments

---

## Possible Improvements

Future iterations could explore:

- More complex obstacle layouts
- Randomized target positions
- Curriculum learning
- Multiple simultaneous agents
- Dynamic obstacles
- Improved observation spaces
- Reward-function experimentation
- Performance comparison across trained policies
- More robust evaluation metrics
- Procedurally generated environments

---

## Project Status

This repository is an experimental AI/game-development project focused on learning and demonstrating reinforcement-learning concepts with Unity ML-Agents.

It includes a trained ONNX model that can be used for inference inside the Unity environment.

---

## Author

**Iheb Jdey**  
Software Engineer · Full-Stack · Mobile · Applied AI

[Portfolio](https://ihebjdey.tn) ·
[LinkedIn](https://www.linkedin.com/in/jdey-iheb) ·
[GitHub](https://github.com/ihebjdey2)
