# WalkEdgeLight

WalkEdgeLight is a project for visualizing nearby walking-surface edges and height discontinuities using camera and depth information such as LiDAR.

The project aims to make difficult-to-see steps, stair edges, and similar walking-surface geometry easier to perceive by overlaying detected geometry on the camera view.

## Project status

WalkEdgeLight is currently in the validation / prototype (PoC) phase.

The initial validation focuses on whether nearby walking-surface geometry can be detected and visualized with sufficient stability using depth information, including PC simulation and real-device experiments.

The current development target includes detecting small height differences around 20 mm. This is a validation target, not a guaranteed detection or safety specification.

## Development architecture

Engine independence is a permanent design principle. The validation environment will migrate gradually from Unity to Godot C#. Existing Unity validation assets are retained; new Unity-specific development is on hold in principle. The production application platform remains undecided.

See [P0-F-62 migration plan](validation/p0-synthetic/P0-F-62-migration-plan.md).

## Documentation policy

Project documentation follows **HLDocS 0.6.1-preview**.

During the validation / PoC phase, formal specifications and formal test specifications are intentionally not required. Findings from prototypes and experiments will be used to determine the formal requirements, specifications, and test specifications before production implementation.

HLDocS: https://github.com/mayusaki3/HLDocS

## Development branches

- `main`: stable project baseline
- `develop`: ongoing development and validation

## License

MIT License.
