Damage mechanics

Player weapons and enemies require two Area2D components: Hitbox and DamageComponent
Hitbox registers when DamageComponent enters area.

Collision layers:
1: Ground
2: Player body & hitbox
3: Player melee damager
4: Player ranged damager
5: Enemy body & hitbox
6: Enemy destructible by ranged
7: Enemy damagers 


Player:
Hitbox collision layer 3 (enemy attacks on this layer)
DamageComponent for player melee attacks: layer 1
DamageComponent for player ranged attacks: layer 1,2

Enemy:
Enemy body (hitting this kills enemy):
Hitbox collision layer 1 (register hits from player melee & ranged)
All attacks on layer 3 (hits player body)

Enemy destructible attack (projectile etc) 
Hitbox collision layer 2 (killable by ranged only)
DamageArea layer 3 (hits player, not other enemy attacks etc)

Hitbox is on global group Hitbox and damage component is on global group Damager.
Both player and enemy script must connect to the hitbox OnAreaEntered signal to monitor incoming
attacks.
