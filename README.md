# GameEngineFinal2D

Move with A and D, shoot with left mouse button.

GameManager is the singleton where it controls the HUD.

Bullets uses object poolling, with a pool size of 100.

In ScoreHUD, I have used Observer to send score data to the HUD text whenever an enemy dies. The game manager will invoke the event when an enemy is removed from the enemy list.

For DirtyFlags, basically everytime there is a check if the gameManager is assigned, it will first check if it is null. This way it does not need to find the game manager and assign it again if it is already assigened

Sources:
Codes from lecture slides
Pass weekly activities and lab assignments I have done