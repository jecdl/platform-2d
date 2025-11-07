# 🎨 GUÍA RÁPIDA - DISEÑO DE NIVELES

## Tips para crear niveles rápido y bien

---

## 🎯 ESTRUCTURA BÁSICA DE UN NIVEL

```
[Inicio] → [Tutorial] → [Desafío 1] → [Descanso] → [Desafío 2] → [Clímax] → [Meta]
```

---

## 📐 TEMPLATE DE NIVEL (10-15 minutos)

### **Nivel Básico Simple:**

```
Longitud: ~100 unidades de ancho
Altura: ~20 unidades

[INICIO]
  ↓
■■■■■■■■■  (Plataforma segura inicial)
  ↓
  Enemy 1  (Enseñar mecánica)
  ↓
■■■  ■■■   (Salto simple)
  ↓
  Coins    (Coleccionables)
  ↓
■■■■■■     (Plataforma con enemy)
  Enemy 2
  ↓
  Gap      (Salto más largo)
  ↓
■■■■■■
  ↓
  [GOAL]
■■■■■■■■
```

---

## 🎨 DISEÑOS POR TIPO DE NIVEL

### **Nivel 1-2 (Tutorial/Fácil):**

**Elementos:**

- Plataformas anchas y cercanas
- 2-3 enemigos Walker simples
- Sin obstáculos letales
- Muchas monedas guiando el camino
- Goal muy visible

**Tiempo:** 10 min

**Layout ejemplo:**

```
Inicio → Walker → Salto pequeño → Coins → Walker → Salto mediano → Goal
```

---

### **Nivel 3, 6, 9 (BOSS):**

**Elementos:**

- Arena cerrada (pantalla completa)
- Piso plano (puede tener 1-2 plataformas flotantes)
- Boss en el centro
- Sin enemigos adicionales
- Sin obstáculos

**Tiempo:** 5 min (¡muy rápido!)

**Layout ejemplo:**

```
■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■ (Piso completo)

          ■■■    ■■■          (2 plataformas opcionales)

            [BOSS]

[Player]                [Goal Invisible]
```

---

### **Nivel 4-5 (Medio):**

**Elementos:**

- Plataformas con gaps moderados
- 4-5 enemigos variados
- 1-2 obstáculos (spikes o plataforma móvil)
- Camino vertical incluido

**Tiempo:** 20 min

**Layout ejemplo:**

```
       ■■■
      /
     /  Flying Enemy
    /
■■■■      ■■■■
              Shooter →
              ■■■■
Spikes ▲▲▲
■■■■■■          ■■■■■
                     Goal
```

---

### **Nivel 7-8 (Difícil):**

**Elementos:**

- Gaps grandes (requieren doble salto)
- 6-8 enemigos
- Múltiples obstáculos
- Secciones verticales
- Falling platforms

**Tiempo:** 30 min

**Layout ejemplo:**

```
                    ■■■ Goal
                   /
              ■■■ (falling)
             /
        ■■■ + Turret
       /
  ■■■ + Spikes
 /
Start + Enemies everywhere
```

---

### **Nivel 10 (Final/Fácil):**

**Elementos:**

- Victoria lap / escape
- Pocos enemigos (o ninguno)
- Plataformas fáciles
- Muchos coleccionables
- Epílogo corto

**Tiempo:** 15 min

---

## ⚡ MÉTODO ULTRA-RÁPIDO (5 min por nivel)

### **1. Copiar template base:**

1. Duplica Level1
2. Renombra a Level_X

### **2. Modificar mínimamente:**

- Cambia posición de 2-3 plataformas
- Agrega 2-3 enemigos diferentes
- Cambia posición de Goal

### **3. Listo!**

- No necesita ser perfecto
- Funcional > Bonito

---

## 🎯 CHECKLIST POR NIVEL

### Antes de marcar como "completo":

- [ ] Player spawn point (inicio)
- [ ] Goal al final (con LevelGoal script)
- [ ] Main Camera con CameraFollow
- [ ] Tilemap con Collider
- [ ] 2-5 enemigos distribuidos
- [ ] Al menos 1 coleccionable
- [ ] Probado (jugable de inicio a fin)

---

## 🚫 ERRORES COMUNES A EVITAR

❌ **Plataformas muy separadas**

- El jugador no puede llegar → Frustración

✅ **Solución:** Usa doble salto para medir distancia

---

❌ **Demasiados enemigos juntos**

- Imposible de pasar → Frustración

✅ **Solución:** Espacia enemigos, da espacio para maniobrar

---

❌ **Camino no claro**

- Jugador se pierde → Frustración

✅ **Solución:** Usa monedas como "breadcrumbs"

---

❌ **Sin checkpoints visuales**

- Jugador no sabe dónde está

✅ **Solución:** Usa backgrounds diferentes por sección

---

## 🎨 DISTRIBUCIÓN DE ENEMIGOS POR NIVEL

### **Nivel 1:**

- 2 Walkers

### **Nivel 2:**

- 2 Walkers + 1 Jumper

### **Nivel 3:**

- 1 Boss (Tank Mech)

### **Nivel 4:**

- 1 Flying + 2 Shooters + 1 Tank

### **Nivel 5:**

- 3 Chargers + 2 Turrets + Spikes

### **Nivel 6:**

- 1 Boss (Cyber Queen)

### **Nivel 7:**

- 3 Speedies + 2 Jumpers + 2 Flyers

### **Nivel 8:**

- Mix de todos + muchos obstáculos

### **Nivel 9:**

- 1 Boss Final (Robo-CEO)

### **Nivel 10:**

- 1-2 Speedies (fácil, épílogo)

---

## 🛠️ HERRAMIENTAS DE UNITY

### **Tilemap Shortcuts:**

- **B** = Brush (pintar)
- **E** = Eraser (borrar)
- **I** = Eyedropper (copiar tile)
- **Ctrl+C / Ctrl+V** = Copiar área

### **Tips:**

- Usa **Grid Snapping** (mantén Ctrl mientras mueves)
- Usa **Prefab Mode** para enemigos (editar todos a la vez)
- **Duplicate** (Ctrl+D) para copiar plataformas

---

## 📦 PREFABS ÚTILES

### Crea estos prefabs reutilizables:

1. **Platform_Small** (3 tiles)
2. **Platform_Medium** (6 tiles)
3. **Platform_Large** (10 tiles)
4. **Enemy_Walker** (configurado)
5. **Enemy_Flying** (configurado)
6. **Spike_Row** (3 spikes)
7. **Coin_Group** (5 monedas)
8. **MovingPlatform_Setup** (con puntos A-B)

**Ventaja:** Drag & drop rápido

---

## 🎯 ESTRATEGIA MAXIMA VELOCIDAD

### **Para 10 niveles en 2 horas:**

**Método Assembly Line:**

1. **Fase 1 - Layout (30 min):**

   - Crea 10 escenas
   - Pinta tilemap básico en cada una
   - Solo plataformas, sin detalles

2. **Fase 2 - Enemigos (30 min):**

   - Agrega enemigos a cada nivel
   - Siguiendo lista de arriba

3. **Fase 3 - Goals & Camera (20 min):**

   - Agrega LevelGoal al final de cada nivel
   - Agrega Camera a cada nivel

4. **Fase 4 - Testing rápido (20 min):**

   - Juega cada nivel 1 minuto
   - Fix solo bugs críticos

5. **Fase 5 - Coleccionables (20 min):**
   - Sprinkle monedas por todos los niveles

**Total: 2 horas para 10 niveles básicos funcionales**

---

## 🎨 TIPS VISUALES RÁPIDOS

### **Backgrounds:**

- Nivel 1-3: Background claro
- Nivel 4-6: Background mediano
- Nivel 7-9: Background oscuro
- Nivel 10: Background especial (victory)

### **Paleta de colores:**

- Usa los backgrounds incluidos en `Assets/Sprites/world/2 Background/`
- Solo arrástralos al fondo de la escena (Z = 10)

---

## ✅ TEST RÁPIDO DE NIVEL

Un nivel está "completo" si:

1. ✅ Puedes llegar de inicio a fin
2. ✅ No hay bugs que impidan progresar
3. ✅ Enemigos funcionan
4. ✅ Goal funciona (carga siguiente nivel)

**NO necesitas:**

- ❌ Arte perfecto
- ❌ Dificultad balanceada al 100%
- ❌ Secretos o easter eggs
- ❌ Animaciones especiales

---

## 📝 TEMPLATE COPY-PASTE

### **Nivel Genérico (copia esto 10 veces):**

```
Nombre: Level_X
Tamaño: 100x20 unidades
Tilemap: Ground (con Composite Collider)

Enemigos:
- [2-5 enemigos según dificultad]

Obstáculos:
- [1-2 obstáculos opcionales]

Coleccionables:
- [5-10 monedas]

Player spawn: (0, 1, 0)
Goal position: (95, 1, 0)
Camera offset: (0, 2, -10)
```

---

## 🚀 RESUMEN ULTRA-RÁPIDO

1. **Duplica escena base** → Renombra
2. **Pinta plataformas** → 5 min
3. **Arrastra 3 enemigos prefab** → 2 min
4. **Coloca Goal** → 1 min
5. **Test rápido** → 2 min
6. **Next!**

**10 niveles = 1.5-2 horas máximo**

---

¡Con estos tips harás 10 niveles jugables en tiempo récord! 🎮✨
