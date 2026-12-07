# GDIM 31 Final: 2D
## Devlogs
### Milestone 1

A technical problem that I encountered in the code was my cat not moving horizontally across the environment that I designed. My first thought when I saw this happen was something being wrong in the Player code specifically the last part of the code where it has OnCollisionEnter2D method. After experimenting with the part of the code it didn't make it better so I had to move past the Player code. I moved onto the Kick Attack script because, I thought maybe something in the Kick actions was restricting it from moving since the cat can turn left and right but it can't move on the ground. For the script, I repeatedly focused on the last part where it has the OnTriggerEnter2D method with the similar thought process that I had with the previous script. That was also getting me nowhere so I moved on from the script. I checked all of the settings in the Player Game Object such as seeing if IsTrigger is checked or if has a Rigidbody and a Capsule Collider. Once I saw that it had everything I figured it was a problem with the collider in the platforms or the ground because something was blocking the cat from moving. The problem turned out to be a Tilemap Collider 2D on one of my tilemap objects that was blocking the cat's Rigidbody2D from moving horizontally. I figured this out by selecting the tilemap objects in the Hierarchy and toggling their Tilemap Collider 2D components in the Inspector. When I unchecked the collider, the cat could move back and forth again, which showed me that the collider was the cause and not my scripts. I fixed it by turning off that Tilemap Collider 2D, and after that the cat could move horizontally again. This taught me that when something behaves oddly in Unity, I should check the Inspector settings on the environment objects (colliders, Is Trigger, size and offset) before assuming my scripts are the problem.

### Milestone 2
A technical problem that I encountered in the code was my kick animation not playing in the air when the cat was jumping. A friend who playtested my game told me that when she jumped and kicked in the air, the kick either didn't play or came late, and the cat continuously stayed in the idle position. When this happened I thought it had something with the animation because the frames were there but something was preventing it from happening. I opened the Animator window from my Player controller and clicked the AnyState -> Kick transition, and it already had Has Exit Time turned off and the kick trigger as its condition, so that transition was fine. Then I checked Player.cs and saw that Kick() calls _animator.SetTrigger("kick") without any check on _isGrounded, so the code wasn't blocking the kick in the air either. That meant the problem had to be somewhere else in the Animator.

The cause turned out to be two transitions. I had an AnyState -> Jump transition with the condition isGrounded = false, which fires every frame while the cat is in the air, so it kept pulling the cat back to Jump right after the kick started. Also, Kick -> Idle had no conditions, so after a kick the cat always went to Idle even if it was still airborne. I fixed it by deleting AnyState -> Jump, adding Idle -> Jump with isGrounded = false and Has Exit Time off, adding the condition isGrounded = true to Kick -> Idle, and adding a new Kick -> Jump transition with isGrounded = false. After that, the kick played right away in the air and the cat returned to the jump pose after it. Now I know to double check the Animator transitions so it meshes into frames and everything works.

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

Hey Alexia! I played your game and there's a couple of glitches. When I was playing, I really liked your nature cabin and your handmade food items I feel like it really added to the gameplay.

Bugs I found:

The burger falls down randomly when the game starts. I'm not sure if that's on purpose.

When I kick the burger and move on, the other furniture glitches out and there's nothing there. This only happens after I kick the burger.

Suggestion: I think your furniture might be glitching out because you might've ordered it wrong on the tile map. If you switch the order making the furniture above the background it might not glitch out during the gameplay.

#### Report 2

Hey Greg! I played your game and I really liked your food sprites. The checklist and everything works, and the explosions and the character's movement work too.

Bugs I found:

There's a lag in the animations, which makes it kind of hard to climb the platforms.

I didn't hear any background music, and I think that's part of the rubric.

I think the timer is supposed to be 30 seconds, but yours is set to 60.

Suggestion: I think the lag might be from the Animator transitions. If Has Exit Time is on, the cat has to finish one animation before the next one can start, so try turning it off. I had a similar problem with my kick animation.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
