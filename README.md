🐶🌲 Dog Park VR – Meta Quest Experience

A playful VR interaction world built with Unity (URP) + Meta XR SDK

🌟 Overview

Dog Park VR is an interactive virtual reality experience designed for Meta Quest.
Built in Unity 2022.3.51f1 (URP) using the Meta XR Interaction SDK, the project lets users:

Pick up and throw a stick

Watch the dog run and fetch it

Interact with UI buttons using poke and hand tracking

Trigger dog actions like Fetch and Bark

Explore a calming low-poly forest with physics-based interactions

This project showcases VR interaction design, AI navigation, hand-based UX, and spatial UI.

🎮 Core Features
🦴 1. Physics-Based Stick Interaction

Grab using Meta Hand Grab Interactable

Throw using controller or hand-tracking

Stick uses Rigidbody physics and realistic arc

Distance grab support (hand ray)

🐕 2. Dog AI (Fetch Mechanic)

Powered by NavMeshAgent AI

Dog detects the thrown stick

Runs toward it

Returns to player

Optional bark / animations

👉 3. VR Poke UI

Built using:

World Space Canvas

Meta Poke Interactable

Interactable Unity Event Wrapper

UI includes:

Throw Stick button

Fetch Command button

Bark button

👋 4. Hand Tracking + Controllers

Hybrid XR rig:

Hand tracking gestures

Direct poke interaction

Grabbing and throwing

🌲 5. Low-Poly Forest Environment

Using stylized props + terrain for:

Comfortable VR performance

Soft colors and readability

6DoF exploration feel

🧠 Tech Stack
System	Tools Used
Game Engine	Unity 2022.3.51f1 (URP)
VR Platform	Meta Quest (All models supported)
XR SDK	Meta XR All-in-One SDK + Interaction SDK
Interaction	Hand Grab, Distance Grab, Poke, Ray
AI	NavMesh Agent (Dog fetch)
Physics	Rigidbodies, Mesh Colliders, URP Lit Materials
UI	World Space Canvas + Poke Interactions
🗂️ Project Structure
Assets/
│
├── Dog/                  # Dog model, animations, sounds
├── Environment/          # Forest props, terrain, materials
├── Interaction/          # XR Grab + Poke logic
├── Scripts/
│   ├── StickThrower.cs   # Handles stick-throw physics
│   ├── DogFetchAI.cs     # Dog’s fetch, bark, return logic
│   └── UIActions.cs      # Button-driven events
│
├── XR/
│   ├── OVRCameraRig      # Meta hybrid rig (Hands + Controllers)
│   └── InteractionSetup  # Ray, Poke, Hand Grab
│
└── Scenes/
    └── Dog_VR_Assignment.unity

📦 How to Build to APK (Meta Quest)
1. Switch to Android:
File → Build Settings → Android → Switch Platform

2. Player Settings:
Scripting Backend: IL2CPP  
Target Architectures: ARM64  
Minimum API Level: 30+  
Color Space: Linear  
XR Loader: Meta XR  

3. Graphics:
Assign URP Asset in Project Settings → Graphics

4. Add your scene:
Build Settings → Add Open Scenes

5. Build:
Build → Save as .apk

6. Install on Quest:

Via SideQuest

Meta Quest Developer Hub

or ADB

🧪 In-VR Controls
Action	Interaction Method
Grab Stick	Hand Grab or Controller Grab
Throw Stick	Throw gesture or controller flick
Poke UI Buttons	Hands (poke) or Ray Pointer
Fetch	UI Button
Bark	UI Button
Look Around	Natural 6DoF head movement
🎤 Screenshots / GIFs

(Add once you upload!)

Dog fetching the stick

Hand poke UI

Forest environment

Stick grab moment

✨ Future Enhancements

Dog tail wag animation

Voice commands (“Come here”, “Sit”)

Weather/day-night cycle

Treat throwing

Multiplayer dog park

Petting interaction using hand tracking

👩‍🎨 Creator

Sharodiya Dutta
UX/UI Designer | XR Developer | Storyteller
Master’s in UX/UI Design & Development @ NYIT

This project blends:

UX thinking

VR interaction design

Spatial UI research

Playful aesthetic design
