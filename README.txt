## CrEasy for YMM4
===============

A YukkuriMovieMaker 4 (YMM4) plugin ported from the AviUtl CrEasy script that simplifies grid-based window and element positioning.

## Features
--------
- 10 layout modes: screen corners, center/edge combinations, subpixel snapping, and randomized scatter (with seed).
- Grid spacing controls for X, Y, and Z axes.
- Window numbering: manual index or automatic calculation based on layer number and interval.
- Screen boundary limits (X/Y deadzone) to prevent elements from going off-screen.
- Pass-through mode for chaining offset calculations.
- Optional background blur and monochrome tinting (AeroGlass-style) with mask support.

## Included Effects
----------------
1. CrEasy — main grid layout and positioning effect.
2. Subpixel-Disabled Coordinates — integer-rounded X/Y/Z offset.
3. Background Blur for CrEasy — blurred background effect with mask and tint options.

## Installation
------------
1. Download or build the plugin DLL.
2. Place the DLL into your YMM4 plugin folder (e.g., user/plugin/CrEasy).
3. Restart YukkuriMovieMaker 4.

## Credits
-------
- Original AviUtl script: CzEasy / CrEasy by suti7yk5032 (https://github.com/suti7yk5032/CzEasy)
- Background blur base: AeroGlass風@hksy by 白水
- YMM4 port: m1tqqqq (and a help from Claude Sonnet 5.6)
