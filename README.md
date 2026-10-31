# GD-HW2

This is an endless 3d car runner i made in unity for the computer game design course. you drive down a night highway at full speed, swerve between lanes to dodge other cars, grab coins and fuel cans, and the road just keeps getting faster and more crowded the longer you survive.

![Main menu](Screenshots/main-menu.png)

![Gameplay](Screenshots/gameplay.png)

## Controls

Left and right arrows switch lanes, car smoothly slides over instead of teleporting. Up and down arrows nudge your speed up or down a bit on top of whatever speed the game has already ramped you to. Esc pauses.

![Pause menu](Screenshots/pause-menu.png)

## Features

Road, obstacle cars, coins and fuel cans are all object pooled so nothing gets instantiated/destroyed mid run. Obstacle cars come as static or moving variants with a few different car models and paint colors so it don't look too repetitive. You got 3 lives, get hit and the car flashes, camera shakes, and your speed gets slammed down to force a real slowdown instead of just losing a life for nothing. Fuel drains over time and fuel cans refill it, run dry and it's game over same as losing all lives. The farther you drive the faster the base speed gets and obstacles spawn denser too. Whole thing runs at night with a clean starfield sky, street lights along the road, neon underglow on your car that gets brighter the faster you go, bloom glow on all the lights, exhaust smoke and spark particles, and random fireworks going off in the sky. High score saves between runs.

![Game over](Screenshots/game-over.png)
