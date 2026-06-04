# YOLO AR Placement Unity

## Overview
This project integrates YOLO object detection with Unity AR Foundation.

Features:
- Real-time camera frame processing
- YOLO object detection using Unity Sentis
- Bounding box visualization
- Detection stability check
- 3D cube placement on detected objects through user tap
- AR object placement workflow

## Unity Version
Unity 2022.3.22f1

## Packages Used
- AR Foundation
- ARCore XR Plugin
- Unity Sentis

## Setup Instructions

1. Clone the repository
2. Open the project in Unity 2022.3.22f1
3. Ensure Android Build Support is installed
4. Open SampleScene
5. Connect an Android device
6. Build and Run

## Project Structure

Assets/
Packages/
ProjectSettings/

## Usage

1. Launch the application
2. Allow camera permission
3. Point the camera toward an object
4. Wait until detection becomes stable
5. Tap the screen
6. A 3D cube is placed relative to the detected object

## Assignment Tasks Completed

- Import and run YOLO model inside Unity
- Process camera frames and perform object detection
- Draw bounding boxes around detected objects
- Ensure detection stability before placement
- Place 3D object on user tap relative to detected object
- Maintain AR object placement after spawning
