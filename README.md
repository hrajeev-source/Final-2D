# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
TODO.
A technical problem that I encountered in the code was my cat not moving horizontally across the environment that I designed. My first thought when I saw this happen was something being wrong in the Player code specifically the last part of the code where it has OnCollisionEnter2D class. After experimenting with the part of the code it didn't make it better so I had to move past the Player code. I moved onto the Kick Attack script because, I thought maybe something in the Kick actions was restricting it from moving since the cat can turn left sand right but it cant move on the ground. For the script, I repeatedly focused on the last part where it has the OnTriggerEnter2D class with the similar thought process that I had with the previous script. That was also getting me nowhere so I moved on from the script. I checked all of the settings in the Player Game Object such as seeing if IsTrigger is checked or if has a Rigidbody and a Capsule Collider. Once I saw that it had everything I figure it was a problem with the collider in the platforms or the ground because something was blocking the cat from moving.The problem turned out to be a collider on the ground/platform objects that was blocking the cat from moving. Once I found it and edited that collider, the cat could move horizontally again. This taught me that when something behaves oddly in Unity, I should check the Inspector settings on the environment objects (colliders, Is Trigger, size and offset) before assuming my scripts are the problem.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
Hey Nia! I tried your game, but I couldn't get very far because the cat wouldn't move or jump when I pressed A/D, the arrow keys or W/Up, so I wasn't able to test the rest of it.

Bugs I found:

The cat doesn't move left or right at all.
The cat doesn't jump.

Suggestion: Since the cat can't move or jump at all, I'd check your colliders in Unity (like the ground or platforms) and your Player movement code, because something might be blocking it. I had a similar issue and it turned out to be a collider.

#### Report 2
Hey! I played your 3D game and it works great. It's fun and the controls felt smooth the whole time.

Bugs I found:

When I crash my ball into a house, the objects fly everywhere. I'm not sure if that's intended, but it was the only issue I noticed.

Suggestion: If the flying isn't intentional, you could raise the Mass or Linear Damping on those objects' Rigidbody so they don't launch so far.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
