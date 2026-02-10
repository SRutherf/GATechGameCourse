Steven Rutherford
srutherford30@gatech.edu
GTID: 904079998


Didn't do anything fancy with the pink ball, just added a custom sound and gave it rigidBall physics so it rolls along the ground.

For the prefab for our game I made two versions of checkpoint rings.

First version is the red ring northeast of the player's initial orientation.
In the inspector you can edit 
	the distance that it projects from its origin
	how many rings it projects from its origin
	how large the furthest ring is and how small the origin ring is
	And there's a check to have it stay stationary or to follow the player.

For the prefab version to meet the hw requirements I also made one which scales up the further the player is away and rotates when the player enters its trigger distance.
The prefab has a ring parent which stores the invisible collider object and a child which stores the actual object.  Did this because otherwise the collider would scale with the ring as it grows.
You can see these three rings west of the player's initial orientation.
In the inspector for the adult you can change 
	the ring ramp up speed time, having take shorter or longer to ramp up its speed to max.
In the inspector for the child ring you can change
	What distance it starts scaling
	what distance it stops scaling
	how small it should scale too and how large it should scale too
	and whether the ring faces the player.

To test that the animation ramps back down when you leave the collider you can inch into the collider and when it starts immediately inch back out.  Then compare that to staying in the collider and going out.  Or just change the ramp up time to be longer for a better timing window.

