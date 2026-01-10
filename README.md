Gravity Manipulator

•Scene Setup

Assets > Assets > Scenes > SampleScene

•Overview

	A Gravity Manipulation Puzzle-Solving Project Inspired from gravity-based puzzle game Sky Beneath. 
	The core mechanics of the game allow gravity shift dynamically Players can navigate environments by changing the direction of gravity.

•Core Features

	1.Dynamic Gravity Shifting – Change Gravity in real time
	2.Character Controller-Based Movement – Custom gravity and motion handling
	3.Consistent Physics Logic – Gravity direction affects player movement and orientation
	4.Responsive Controls – Emphasis on Control and player readability.


•Player Controller & Gravity System

	The player controller is implemented using Unity’s Character Controller, allowing full control over movement and gravity behavior.

	Key Details:

	•Gravity is applied manually rather than using the physics engine
	•Movement vectors are recalculated based on the current gravity direction
	•Quaternion.Slerp is used to smoothly interpolate:
	•Player rotation when gravity changes
	•Camera orientation
	•Alignment to new surfaces Using Slerp ensures constant rotational speed and prevents distortion or snapping during large rotation angles, which is especially important when rotating gravity in 3D space.

•Gameplay Mechanics

	•Gravity can be shifted between multiple directions (e.g., up, down, left, right)
	•Player orientation smoothly adjusts to the new gravity direction
	•Environmental geometry supports gravity-based traversal
	•The design encourages experimentation over punishment

•Controls

	•Movement – WASD Keys
	•Jump - Space
	•Changes Gravity :
		1.Hologram Direction for gravity change – Arrow Keys
		2.Confirm Change – Enter

•Technology Stack

	•Engine: Unity 6
	•Unity Version : 6000.0.51f
	•Movement System: Character Controller
	•Language: C#
	•Platform: PC

## License
All Rights Reserved.
