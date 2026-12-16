# SteadyHead for Unity

Editor package for [SteadyHead](https://github.com/AntreasKouloumis/SteadyHead).

Open **Window > Analysis > SteadyHead**, pick the XR camera (the main camera is used if you leave it empty), click **Scan open scene**, then **Export report**. The report is written to `SteadyHeadReports/<Scene>.steadyhead.json`.

It checks:

- world-space canvases: direct-touch panels within 0.46 m, ray panels between 0.8 and 3 m, nothing in the 0.5 to 0.8 m band, no head-locked canvases;
- UI selectables and XR interactables: at least 2.5 degrees from the camera, at least 12 mm apart on a panel;
- locomotion: teleport and snap turn offered next to smooth movement, a vignette with continuous movement (XR Interaction Toolkit and Meta Interaction SDK types are found by name, so neither is a dependency);
- camera authority: no Animator, Animation, shake or bob on the camera or its rig.

The thresholds come from Meta's design guidelines; see the skill's references for each source.

Install from git: `https://github.com/AntreasKouloumis/SteadyHead.git?path=/Packages/com.ludograde.steadyhead`
