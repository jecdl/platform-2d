# 🎮 PLATAFORMAS 2D - GUÍA DE CONFIGURACIÓN RÁPIDA

## ✅ SCRIPTS COMPLETADOS

Todos los scripts C# están creados. Ahora necesitas configurar Unity manualmente.

---

## 📋 PASOS A SEGUIR EN UNITY

### **PASO 1: CONFIGURAR INPUT SYSTEM** ⏱️ 5 min

1. Ya tienes `InputSystem_Actions.inputactions` en Assets/
2. Abre el archivo y asegúrate de tener estas acciones:

   - **Move** (Value: Vector2) - Binding: WASD / Arrow Keys
   - **Jump** (Button) - Binding: Space / Gamepad Button South

3. Marca "Generate C# Class" en el Inspector
4. Click "Apply"

### **PASO 2: CONFIGURAR CAPAS (LAYERS)** ⏱️ 2 min

1. Edit → Project Settings → Tags and Layers
2. Agrega estos Layers:

   - `Ground`
   - `Player`
   - `Enemy`
   - `Collectible`

3. Agrega estos Tags:
   - `Player`
   - `Enemy`
   - `Boss`
   - `Ground`
   - `Collectible`

### **PASO 3: CONFIGURAR PHYSICS 2D** ⏱️ 2 min

1. Edit → Project Settings → Physics 2D
2. Layer Collision Matrix:
   - ✅ Player colisiona con: Ground, Enemy
   - ✅ Enemy colisiona con: Ground, Player
   - ❌ Enemy NO colisiona con: Enemy

### **PASO 4: CREAR JUGADOR (BIKER)** ⏱️ 10-15 min

1. **Crear GameObject:**

   - Hierarchy → Create Empty → Nombre: "Player"
   - Tag: "Player", Layer: "Player"

2. **Agregar componentes:**

   - Add Component → Rigidbody2D

     - Mass: 1
     - Linear Drag: 0
     - Gravity Scale: 3
     - Freeze Rotation Z: ✅

   - Add Component → Capsule Collider 2D

     - Ajusta el tamaño a tu sprite

   - Add Component → Player Controller (script)
   - Add Component → Player Health (script)

3. **Agregar Sprite y Animator:**
   - Create Child Empty → "Visual"
   - Add Component → Sprite Renderer
   - Add Component → Animator
4. **Crear Animaciones del Biker:**

   - Window → Animation → Animation
   - Crea estas animaciones usando los sprites de `Assets/Sprites/characters/1 Biker/`:
     - `Biker_Idle` (loop)
     - `Biker_Run` (loop)
     - `Biker_Jump` (no loop)
     - `Biker_Death` (no loop)
     - `Biker_Hurt` (no loop)

5. **Configurar Animator Controller:**

   - Crea parámetros:

     - Float: `Speed`
     - Bool: `IsGrounded`
     - Trigger: `Jump`
     - Trigger: `Death`
     - Trigger: `Hurt`

   - Crea transiciones entre animaciones

6. **Configurar GroundCheck:**
   - Player → Create Empty Child → "GroundCheck"
   - Posición: Abajo de los pies del jugador
   - En Player Controller: Arrastra GroundCheck al campo
   - Ground Check Radius: 0.2
   - Ground Layer: Selecciona "Ground"

### **PASO 5: CREAR ENEMIGOS** ⏱️ 20-30 min

**Tienes 10 tipos de enemigos:**

1. **EnemyBase** - Enemigo básico patrulla
2. **FlyingEnemy** - Vuela arriba/abajo
3. **ShooterEnemy** - Dispara proyectiles
4. **ChargerEnemy** - Se lanza hacia el jugador
5. **JumperEnemy** - Salta constantemente
6. **TurretEnemy** - Torre estática que dispara
7. **SpeedyEnemy** - Rápido y débil
8. **TankEnemy** - Lento y fuerte
9. **Obstáculos**: MovingPlatform, FallingPlatform
10. **Hazards**: Spikes, pits

**Para crear un enemigo básico:**

1. Create Empty → "Enemy_Walker"
2. Tag: "Enemy", Layer: "Enemy"
3. Add Component → Rigidbody2D
   - Freeze Rotation Z: ✅
   - Gravity Scale: 3
4. Add Component → Box Collider 2D
5. Add Component → Enemy Base (script)
6. Agregar sprite y animator

7. **Crear Empty Children para checks:**

   - "GroundCheck" (adelante, abajo)
   - "WallCheck" (adelante, centro)
   - "StompCheck" (arriba del enemigo)

8. **Configurar en Inspector:**

   - Arrastra los transforms a los campos correspondientes
   - Ground Layer: "Ground"
   - Player Layer: "Player"

9. **Repite para otros tipos de enemigos** con sus respectivos scripts

### **PASO 6: CREAR BOSSES** ⏱️ 15-20 min

1. Similar a enemigos pero usa el script `BossEnemy`
2. Crea Empty Child "FirePoint" para proyectiles
3. Health: 10
4. Crea prefab de proyectil:
   - Sprite (círculo/bola)
   - Circle Collider 2D (Is Trigger: ✅)
   - Rigidbody2D (Gravity: 0)
   - Script: EnemyProjectile

### **PASO 7: CREAR SISTEMA DE NIVELES** ⏱️ 30-60 min

**Estructura de cada nivel:**

1. **Crear escena nueva:** Scenes → Level1

2. **Agregar Tilemap:**

   - GameObject → 2D Object → Tilemap → Rectangular
   - Window → 2D → Tile Palette
   - Crea paleta con los tiles de `Assets/Sprites/world/1 Tiles/`
   - Pinta el nivel (plataformas, suelo)
   - Tilemap Layer: "Ground"
   - Add Component → Tilemap Collider 2D
   - Add Component → Composite Collider 2D
   - Rigidbody 2D: Body Type = Static

3. **Agregar Background:**

   - Usa sprites de `Assets/Sprites/world/2 Background/`
   - Z position más atrás

4. **Agregar Player** (prefab)

5. **Agregar Enemigos** (distribuidos por el nivel)

6. **Agregar Goal:**

   - Create Empty → "LevelGoal"
   - Add Component → Box Collider 2D (Is Trigger: ✅)
   - Add Component → Level Goal (script)
   - Pon al final del nivel

7. **Agregar Coleccionables:**

   - Create Empty → "Coin"
   - Sprite
   - Circle Collider 2D (Is Trigger: ✅)
   - Script: Collectible
   - Tag: "Collectible"

8. **Agregar Cámara:**

   - Main Camera → Add Component: Camera Follow
   - Arrastra Player al campo Target

9. **Duplica la escena 10 veces** para Level1, Level2... Level10
   - Level3, 6, 9 = Boss levels

### **PASO 8: CREAR UI** ⏱️ 20-30 min

**Escena MainMenu:**

1. Create → UI → Canvas
2. Agregar:
   - Text (TMP): "PLATAFORMAS 2D"
   - Button: "JUGAR"
   - Button: "CRÉDITOS"
   - Button: "SALIR"
3. Crear GameObject vacío → Add Component: Main Menu (script)
4. Conectar botones en Inspector

**HUD en cada nivel:**

1. Canvas → Create UI:
   - Text (TMP): Score
   - Text (TMP): Level
   - Images: Hearts (vida)
2. GameObject → UI Manager (script)
3. Conectar elementos en Inspector

**Panel Game Over:**

1. Canvas → Panel → "GameOverPanel"
2. Text: "¡EL PERSONAJE HA MUERTO!"
3. Desactivar por defecto

**Panel Pause:**

1. Canvas → Panel → "PausePanel"
2. Botones: Resume, Main Menu, Quit
3. Desactivar por defecto

### **PASO 9: CREAR MANAGERS** ⏱️ 10 min

1. **Crear GameObject vacío: "GameManager"**

   - Add Component: Game Manager
   - Don't Destroy On Load
   - Configurar level names

2. **Crear GameObject vacío: "AudioManager"**

   - Add Component: Audio Manager
   - Aquí agregarás los audio clips cuando los consigas

3. **Crear GameObject vacío: "ScoreManager"**
   - Add Component: Score Manager

### **PASO 10: CONSEGUIR Y AGREGAR AUDIO** ⏱️ 15-20 min

**Descargar de OpenGameArt.org o Freesound.org:**

**Música necesaria:**

- MenuMusic.mp3
- LevelMusic.mp3
- BossMusic.mp3

**SFX necesarios:**

- Jump.wav
- Hurt.wav
- Death.wav
- EnemyKill.wav
- EnemyDeath.wav
- Collect.wav
- LevelComplete.wav
- Victory.wav
- BossAttack.wav
- BossHurt.wav
- BossDefeat.wav
- ButtonClick.wav

**Agregar a AudioManager:**

1. Importa todos los archivos a `Assets/Audio/`
2. En AudioManager Inspector, expande Music Tracks y SFX
3. Arrastra cada audio clip y nombra exactamente como arriba

---

## 🎯 RESUMEN DE 10 ENEMIGOS/OBSTÁCULOS

1. ✅ **Walker Enemy** (EnemyBase) - Patrulla básico
2. ✅ **Flying Enemy** - Vuela
3. ✅ **Shooter Enemy** - Dispara
4. ✅ **Charger Enemy** - Embiste
5. ✅ **Jumper Enemy** - Salta
6. ✅ **Turret Enemy** - Torre fija
7. ✅ **Speedy Enemy** - Rápido
8. ✅ **Tank Enemy** - Tanque
9. ✅ **Spikes** (Hazard) - Pinchos
10. ✅ **Moving Platform** - Plataforma móvil

---

## 🎮 FLUJO DEL JUEGO

**Niveles 1-2-3:**

- Nivel 1: Normal
- Nivel 2: Normal
- Nivel 3: BOSS → Al derrotar, CHECKPOINT activado

**Si mueres en Nivel 2 o 3:** Vuelves a Nivel 1

**Si mueres después del checkpoint:** Vuelves al nivel del checkpoint

**Niveles 4-5-6, 7-8-9:** Mismo patrón

**Nivel 10:** ¡Victoria!

---

## 📝 DOCUMENTACIÓN PDF (Hacer al final)

Incluye:

1. **Historia:** Inventar una historia simple
2. **Personaje:** Biker (motociclista)
3. **Enemigos:** Lista de los 10 con descripción
4. **Mecánicas:** Saltar, doble salto, saltar sobre enemigos
5. **Niveles:** Descripción de cada nivel
6. **Screenshots:** Capturas del juego
7. **Clasificación:** E (Everyone)
8. **Tipo:** Plataformas 2D
9. **Link GitHub**
10. **Link Itch.io**

---

## ⚠️ TROUBLESHOOTING

**El jugador no se mueve:**

- Verifica Input System configurado
- Verifica Rigidbody2D attached

**Enemigos caen del mundo:**

- Agrega GroundCheck y WallCheck
- Configura los Layers correctamente

**Animaciones no funcionan:**

- Verifica parámetros en Animator
- Verifica nombres exactos (Speed, IsGrounded, etc.)

**Audio no suena:**

- Verifica clips asignados en AudioManager
- Verifica nombres exactos

---

## 🚀 PUBLICAR

**GitHub:**

```bash
git init
git add .
git commit -m "Initial commit"
git remote add origin [tu-repo]
git push -u origin main
```

**Itch.io:**

1. Build Settings → WebGL Build
2. Sube a itch.io
3. Configura como público

---

## ⏱️ TIEMPO ESTIMADO TOTAL

- Configuración básica: 1-2 horas
- Crear jugador: 30 min
- Crear enemigos (10): 1-2 horas
- Crear niveles (10): 2-4 horas
- UI completa: 1 hora
- Audio: 30 min
- Testing: 1 hora
- Documentación: 30 min
- Publicar: 30 min

**TOTAL: 8-12 HORAS**

---

¿Dudas? Avísame y te ayudo específicamente con lo que necesites.
