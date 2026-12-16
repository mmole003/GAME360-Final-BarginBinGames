
The Primitive Chronicles
Fantasy ARPG with party building.
Team members - Madelyn Molen - Role: Lead Dev, Art Director, Coder
Status - Currently have player controls and enemies, improved level layout, working on new models for enemies.



GAME 360 - Madelyn Molen

How to play
WASD = Up Down Left Right Space = Jump Left Click = Swing Right Click = Block 1 = Slam (Deal damage in a radius area and push enemies back) 2 = Roar (Let out a roar that reinvigorates the player and deals minimal damage in an area.)


PATTERNS

## Singletons

Singelton
Class:GameManager 
What it holds: Manages the overall game state
Why it's a singleton: Provides global access through GameManager.Instance, accessed by scripts like PlayerController


Singleton 2
Class: GemManager

What it holds: Score data for number of gems player has interacted with, debug in console to check if code and interaction are working

Why it's a singleton: Every gem can access the manager instead of having individual code, that code then manages the integer number for how many gems have been collected.

Event: PlayerHealth.OnHealthChanged

Listener 1: PlayerTakeDamage

Listener 2: PlayerHealthUI

## Observers

Observer 1
Event: GemManager.OnGemsChanged

Listener 1: GEMUI

Listener 2: DoorInteraction

Observer 2: 
Event: PlayerMana.OnManaChanged
Listener 1: ManaBarUI

Observer 3
Event: PlayerHealth.OnHealthChanged
Listener: HealthUI

Observer 4:
Event: DoorInteraction.OnLevelCompleted
Listener: LevelComplete UI

## State machines

Game states: Game Manager - Playing, Paused, GameOver

How it changes: Playing is the default state but will move to the Pause State when "esc" is pressed and then return back to the Playing State when either the return button in the ui is pressed or "esc" is pressed again. The game transitions to GameOver state when the player's hp hits zero. 

Character states: Player Controller - Walking, Attacking, Dead, Idle

How it changes: Walking is invoked when W or S keys are pressed then the Attacking state is transitioned to when pressing left mouse button. The Dead state is transitioned to when the player's hp reaches zero. Idle as a state is called when the player is not pressing wasd. 


EnemyStateMachine - Search, Patrol, Attack, Base <- extra state machine I had already made that controls enemy Ai

How it changes: Base state controls the basic enemy functions, the attack state switches over when the ray for the eyesight of the enemy collides with the Player or objects tagged with "player" and pursues them and attacks dealing damage when within range. The search state is invoked when the enemy loses line of site or the ray no longer collides with the player after a certain time which it will then search the area to try and find the player once more. The Patrol state is when the enemy has not seen the player or after a period of time in the search state fails to find the player and returns to its path nodes to walk a designated area. 

## Object Pools 

OPArrows - An object pool for the arrows the companion was meant to use during their basic attack and abilities, spawns ten arrows that are reused instead of continuously spawning new arrows

## Scriptable Objects

AbilityData - A scriptable object made to handle the varied abilities of the characters that new abilities can easily be made and their stats edited to fit their intended result. For example the character Medora has a slam and roar ability but have different stats and tags due to being different kinds of abilities all while still utilizing the scriptable object as a base.

## Help I used

Task 2

I reused a lot of the code from within class and built upon it, mainly the gem collection using the coin collectables we made and the score code for my "gem collected" UI. I also reused code from the Unity Essentials course project that comes with unity, specifically their 3D essentials. The code borrowed was used for the player movement.

I also used a variety of tutorials

https://www.youtube.com/watch?v=aNZw588BQBo&t=112s ^Used for making my melee combat though had to be tweaked for a 3rd person view

https://www.youtube.com/playlist?list=PLGUw8UNswJEOv8c5ZcoHarbON6mIEUFBC ^Much of my code came from this series in regards to the enemy AI and behaviors they can cycle through such as following, attacking, searching, and patrolling.

https://www.youtube.com/watch?v=NY_fzd8g5MU&t=509s ^This tutorial was to better understand observer patterns and helped when making my observer pattern code for my player health.

I did use Github copilot AI since I have a github subscription, this was used both to help with syntax errors or solving mistakes such as misplacing my C# scripts in the wrong location. I did use it to help with my player block script since I couldn't get it to work on my own when translating the controls from 1st to 3rd person.

TASK 3

I used the same first person shooter tutorial linked above because he shows how to make state machines. As well as chatgpt and the microsoft visual studio ai to help me find syntax errors within my code.


Final

https://youtu.be/Y0noXnh78q4?si=GpjCJtf72DwTXGjh 
^Series and specifically this video was used for making the abilities and their UI components like the cooldown overlay

https://www.youtube.com/watch?v=EQHdi5rX5fs&t=3915s
^ Video was used to make my models

 I used the Github AI to help me in writing the arrow projectile pool script since I ran into some syntax errors and mistakes in my code I was struggling to solve.

Additional help was given by Morgan the Game Design code tutor who helped me clean up my code and assisted me in writing my scripts, specifically the initial interaction system with Interactables.cs and InteractionController.cs


## GDD PDF
[Molen GDD (1).pdf](https://github.com/user-attachments/files/36414323/Molen.GDD.1.pdf)

## Screenshots
<img width="818" height="457" alt="image" src="https://github.com/user-attachments/assets/7d3cd2a6-4b9a-4604-b247-2767a235eca9" />

<img width="807" height="455" alt="image" src="https://github.com/user-attachments/assets/ced0b2b7-7a96-471c-86c5-cbd98e71f9e5" />

<img width="817" height="462" alt="image" src="https://github.com/user-attachments/assets/dc36ac9c-d5d0-4cc9-82bf-c8cfa03fe618" />



## Credit
The background music is royalty free from Pixabay and by Alex-Morgan, https://pixabay.com/music/search/temple/

All sound effects and audios were from pixabay and are royalty free to use.

## Post Mortem 

What Worked: What worked was working by myself, I had a lot of flexibility and was able to get work done without relying on others. The ability scriptable object was the best work I did and made making my abilities really easy. I really liked making my own models and textures as well, I felt I was able to apply a lot of my skills and know how.

What Didn't: My plans for a boss and companion system. Since I was the only member on my team and I kept having personal problems pop up it meant work slowed down a lot and I could not complete everything I wanted to. I also probably spent too much time making models, textures, as well as rigging instead of simpler place holders without textures and ignoring custom rigging and animation.

What I would add next: I want to add the cut content of companions and a boss, they're really doable and I already have a lot of the groundwork laid out, it just needs to be finished. 
