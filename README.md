# 🎮 Plataformas 2D - Unity Game Project

<div align="center">

![Unity](https://img.shields.io/badge/Unity-2022.3_LTS-black?style=for-the-badge&logo=unity)
![C#](https://img.shields.io/badge/C%23-10.0-blue?style=for-the-badge&logo=csharp)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Mac%20%7C%20Linux%20%7C%20WebGL-green?style=for-the-badge)
![License](https://img.shields.io/badge/License-Educational-orange?style=for-the-badge)

**Juego de plataformas 2D estilo Mario Bros desarrollado en Unity**

[🎮 Jugar Online](#) • [📖 Documentación](#) • [🐛 Reportar Bug](#)

</div>

---

## 📋 Tabla de Contenidos

- [Sobre el Proyecto](#sobre-el-proyecto)
- [Características](#características)
- [Capturas de Pantalla](#capturas-de-pantalla)
- [Requisitos](#requisitos)
- [Instalación](#instalación)
- [Controles](#controles)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Tecnologías](#tecnologías)
- [Créditos](#créditos)
- [Licencia](#licencia)

---

## 🎯 Sobre el Proyecto

Plataformas 2D es un juego de acción y plataformas inspirado en clásicos como Super Mario Bros y Mega Man. El jugador debe atravesar 10 niveles llenos de enemigos y obstáculos, enfrentándose a 3 poderosos bosses en su camino.

### ✨ Características Principales

- ✅ **10 Niveles Completos** - Diseño progresivo de dificultad
- ✅ **3 Boss Fights Épicos** - Uno cada 3 niveles
- ✅ **10 Tipos de Enemigos/Obstáculos** - Variedad de mecánicas
- ✅ **Sistema de Checkpoints** - Guarda progreso después de cada boss
- ✅ **Mecánicas Clásicas** - Saltar sobre enemigos estilo Mario
- ✅ **Doble Salto** - Habilidad especial del jugador
- ✅ **Sistema de Vidas** - 3 corazones recuperables
- ✅ **Coleccionables** - Monedas y gemas para puntos
- ✅ **Audio Completo** - Música y efectos de sonido
- ✅ **UI Completa** - Menú, HUD, Game Over, Victoria

---

## 📸 Capturas de Pantalla

> _[Próximamente - Agrega screenshots de tu juego aquí]_

---

## 💻 Requisitos

### Para Jugar (WebGL):

- Navegador web moderno (Chrome, Firefox, Edge)
- Conexión a internet

### Para Desarrollar:

- Unity 2022.3 LTS o superior
- Visual Studio 2022 / Rider
- Git (opcional)
- 2GB espacio en disco

---

## 🚀 Instalación

### Clonar el Repositorio

```bash
# HTTPS
git clone https://github.com/TU-USUARIO/platform2d.git

# SSH
git clone git@github.com:TU-USUARIO/platform2d.git

# Navegar al directorio
cd platform2d
```

### Abrir en Unity

1. Abre Unity Hub
2. Click "Add" → Selecciona la carpeta `platform2d`
3. Abre el proyecto
4. Espera a que importe los assets
5. Abre la escena `MainMenu` en `Assets/Scenes/`

### Ejecutar

1. Presiona el botón **Play** ▶️ en Unity
2. O Build → Build and Run

---

## 🎮 Controles

| Acción              | Teclado           | Gamepad         |
| ------------------- | ----------------- | --------------- |
| **Mover Izquierda** | A / ←             | Stick Izquierdo |
| **Mover Derecha**   | D / →             | Stick Izquierdo |
| **Saltar**          | Espacio           | A / X           |
| **Doble Saltar**    | Espacio (en aire) | A / X (en aire) |
| **Pausa**           | ESC               | Start           |

---

## 📁 Estructura del Proyecto

```
platform2d/
├── Assets/
│   ├── _Scripts/           # Todos los scripts C#
│   │   ├── Player/         # Scripts del jugador
│   │   ├── Enemies/        # Scripts de enemigos
│   │   ├── Managers/       # GameManager, AudioManager, etc.
│   │   ├── UI/             # Scripts de interfaz
│   │   ├── Items/          # Coleccionables
│   │   ├── Level/          # Scripts de nivel
│   │   ├── Obstacles/      # Obstáculos
│   │   └── Camera/         # Control de cámara
│   │
│   ├── Sprites/            # Assets visuales
│   │   ├── characters/     # Personajes (Biker, Punk, Cyborg)
│   │   ├── enemies/        # Sprites de enemigos
│   │   ├── bosses/         # Sprites de bosses
│   │   └── world/          # Tiles, backgrounds, objetos
│   │
│   ├── Audio/              # Música y efectos de sonido
│   ├── Scenes/             # Escenas del juego
│   ├── Prefabs/            # Prefabs reutilizables
│   └── Settings/           # Configuraciones de proyecto
│
├── ProjectSettings/        # Configuración de Unity
├── Packages/               # Paquetes de Unity
└── [Documentación]/        # Archivos .md de ayuda
    ├── INSTRUCCIONES_UNITY.md
    ├── RECURSOS_AUDIO.md
    ├── PLANTILLA_DOCUMENTACION.md
    ├── GUIA_PUBLICACION.md
    └── CHECKLIST_MAESTRO.md
```

---

## 🛠️ Tecnologías

- **Motor:** Unity 2022.3 LTS
- **Lenguaje:** C# 10.0
- **Input:** Unity Input System
- **Physics:** Unity Physics2D
- **Animación:** Unity Animator
- **Audio:** Unity Audio System
- **UI:** Unity UI / TextMeshPro

---

## 👾 Enemigos y Obstáculos

### Enemigos (8 tipos):

1. **Walker** - Patrulla básico
2. **Flying** - Enemigo volador
3. **Shooter** - Dispara proyectiles
4. **Charger** - Embiste al jugador
5. **Jumper** - Salta constantemente
6. **Turret** - Torre estática
7. **Speedy** - Rápido y débil
8. **Tank** - Lento pero resistente

### Obstáculos (2 tipos):

9. **Spikes** - Pinchos letales
10. **Moving Platform** - Plataformas móviles

---

## 🎵 Audio

### Música:

- Menú principal
- Niveles normales
- Batalla contra boss

### Efectos de Sonido:

- Salto, daño, muerte
- Enemigos
- Coleccionables
- Victoria

**Fuentes:** OpenGameArt.org, Freesound.org, Incompetech.com

---

## 🎓 Sistema de Niveles

```
Nivel 1 → Nivel 2 → Nivel 3 (BOSS) ⭐ Checkpoint
                            ↓
Nivel 4 → Nivel 5 → Nivel 6 (BOSS) ⭐ Checkpoint
                            ↓
Nivel 7 → Nivel 8 → Nivel 9 (BOSS) ⭐ Checkpoint
                            ↓
                        Nivel 10 🏆 Victoria
```

**Sistema de muerte:**

- Si mueres antes del primer checkpoint → Regresas a Nivel 1
- Si mueres después de un checkpoint → Regresas al checkpoint

---

## 🤝 Contribuir

Este es un proyecto académico, pero si quieres experimentar:

1. Fork el proyecto
2. Crea una branch (`git checkout -b feature/amazing-feature`)
3. Commit tus cambios (`git commit -m 'Add amazing feature'`)
4. Push a la branch (`git push origin feature/amazing-feature`)
5. Abre un Pull Request

---

## 🙏 Créditos

### Desarrollo

- **[Tu Nombre]** - Programación y diseño

### Assets

- **CraftPix** - Sprites de personajes, enemigos y world
- Licencia incluida en los archivos de assets

### Audio

- **Kevin MacLeod** - Música (incompetech.com)
  - Licensed under Creative Commons: By Attribution 4.0
- **OpenGameArt.org** - Efectos de sonido
- **Freesound.org** - Efectos de sonido adicionales

### Herramientas

- Unity Technologies - Motor de juego
- Microsoft - Visual Studio

---

## 📄 Licencia

Este proyecto es para uso **educativo** únicamente.

- Código: Libre para aprendizaje y modificación
- Assets: Sujetos a sus respectivas licencias (ver carpetas de sprites)

---

## 📞 Contacto

**[Tu Nombre]**

- GitHub: [@tu-usuario](https://github.com/tu-usuario)
- Email: tu-email@ejemplo.com
- Itch.io: [tu-usuario.itch.io](https://tu-usuario.itch.io)

---

## 🎮 Jugar Ahora

**🌐 Versión Web:** [Jugar en Itch.io](https://tu-usuario.itch.io/tu-juego)

**💾 Descargar:** [Releases](https://github.com/tu-usuario/platform2d/releases)

---

<div align="center">

**⭐ Si te gustó el proyecto, dale una estrella! ⭐**

Made with ❤️ and Unity

</div>
