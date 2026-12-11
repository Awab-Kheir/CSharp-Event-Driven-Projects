
# C# Event-Driven Projects

## Overview

A collection of practical Windows Forms projects developed using C# and .NET Framework 4.8, focusing on event-driven programming, custom events, delegates, and reusable user controls.

The purpose of this repository is to strengthen my understanding of event-driven application development and communication between different application components through practical implementations.

## Technologies Used

- C#
- .NET Framework 4.8
- Windows Forms (WinForms)
- Visual Studio

## Key Programming Concepts

- Event-Driven Programming
- Events and Delegates
- Custom Events
- Generic `EventHandler<T>`
- Custom EventArgs
- Event Publishing and Subscription
- Object-Oriented Programming (OOP)
- Encapsulation and Inheritance
- Reusable User Controls
- Timer Events

## Projects

| Project | Description |
| --- | --- |
| [Traffic Light Simulation](#traffic-light-simulation) | An interactive traffic light simulation demonstrating custom events, reusable user controls, coordinated traffic signals, and violation handling. |

---

## Traffic Light Simulation

An interactive Windows Forms application that simulates four traffic lights and allows the user to control a vehicle moving along a predefined path.

The project focuses on communication between reusable traffic light user controls and the main form through custom events.

### Features

- Four traffic lights using a reusable custom User Control.
- Configurable red, orange, and green light durations.
- Countdown timers for traffic light transitions.
- Coordination between traffic lights through custom events.
- Forward and backward vehicle movement.
- Automatic vehicle image rotation based on movement direction.
- Traffic light validation before crossing.
- Traffic violation detection and counting.
- Traffic violation notification dialogs.
- Simulated driving license detention after three violations.
- Vehicle movement disabled after reaching the maximum violation limit.

### Event-Driven Implementation

Each traffic light control exposes custom events that allow other application components to respond to traffic light transitions.

Implemented events include:

- RedLightOn
- RedLightOff
- OrangeLightOn
- GreenLightOn
- GreenLightOff

The events use a custom EventArgs class to provide information about the current traffic light state and its duration.

The main form subscribes to traffic light events to coordinate the signals and manage the simulation.

### Screenshots

#### Traffic Light Simulation

![Traffic Light Simulation](screenshots/TrafficLightSimulation/01-traffic-light-simulation.png)

#### Traffic Violation

![Traffic Violation](screenshots/TrafficLightSimulation/02-traffic-violation.png)

#### Driving License Detention

![Driving License Detention](screenshots/TrafficLightSimulation/03-license-detention.png)

### How to Run

1. Clone this repository:

   ```bash
   git clone https://github.com/Awab-Kheir/CSharp-Event-Driven-Projects.git
   ```

2. Open the `TrafficLightSimulation` directory.
3. Open `trafic light Project.sln` using Visual Studio.
4. Make sure .NET Framework 4.8 is installed.
5. Build the solution and run the application.

---

## Learning Objectives

These projects were developed to practice and strengthen my understanding of:

- Designing event-driven applications.
- Creating and handling custom events.
- Using delegates and custom EventArgs.
- Building reusable Windows Forms user controls.
- Managing communication between application components.
- Implementing timer-based application logic.
- Applying object-oriented programming principles.
- Separating reusable control logic from application-specific behavior.

## Image Credits

Some graphical assets used in the Traffic Light Simulation project were obtained from [Vecteezy](https://www.vecteezy.com/).

Third-party graphical assets remain subject to their respective license terms.

## Author

**Awab Kheir**

[GitHub Profile](https://github.com/Awab-Kheir)
