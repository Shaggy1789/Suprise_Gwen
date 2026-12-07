# Spider Gwen - Unity 2D Project

Proyecto de juego 2D en Unity protagonizado por Spider Gwen (Gwen Stacy / Spider-Woman).

## 🎮 Estado Actual

**Versión:** Early Development / Prototipo  
**Engine:** Unity 2022.3+ (URP 2D)  
**Plataforma objetivo:** PC / WebGL

## 📁 Estructura del Proyecto

```
Spider_gwen/
├── Assets/
│   ├── Scenes/
│   │   ├── Menu.unity          # Pantalla principal / menú
│   │   └── Level_01.unity      # Primer nivel jugable
│   ├── Sprites/
│   │   ├── Indie/              # Sprites del personaje (6 frames)
│   │   └── walk/               # Animación de caminar (8 frames)
│   ├── Settings/
│   │   ├── InputSystem_Actions.inputactions  # Controles (New Input System)
│   │   ├── UniversalRP.asset   # Configuración URP 2D
│   │   └── Renderer2D.asset    # Renderer 2D para luces/sombras
│   ├── TextMesh Pro/           # Sistema de texto UI
│   └── Scripts/                # (Pendiente - por crear)
├── ProjectSettings/            # Configuración del proyecto Unity
└── Packages/                   # Paquetes Unity (URP, Input System, TextMeshPro)
```

## ✨ Características Implementadas

- [x] **Proyecto Unity configurado** con URP 2D
- [x] **Sistema de Input** (New Input System) configurado
- [x] **Dos escenas base**: Menú principal y Nivel 01
- [x] **Sprites del personaje**: 
  - 6 frames "Indie" (poses/idle)
  - 8 frames animación de caminar
- [x] **TextMesh Pro** integrado para UI
- [x] **Configuración de iluminación 2D** (URP 2D Renderer)
- [x] **Repositorio Git** con .gitignore apropiado para Unity

## 🚧 Próximos Pasos (Roadmap)

### Prioridad Alta
- [ ] **Player Controller** - Movimiento, salto, wall-jump, dash
- [ ] **Animator Controller** - Máquina de estados para animaciones
- [ ] **Camera Follow** - Cinemachine o script personalizado
- [ ] **Sistema de combate** - Ataque básico, combo, web-shoot

### Prioridad Media
- [ ] **Enemigos básicos** - IA simple (patrulla, persecución)
- [ ] **Collectibles** - Items, vida, power-ups
- [ ] **UI/HUD** - Vida, puntuación, mini-mapa
- [ ] **Sistema de guardado** - PlayerPrefs / JSON

### Prioridad Baja
- [ ] **Menú pause/settings**
- [ ] **Efectos de partículas** (polvo al correr, impacto)
- [ ] **Sonido/Música** - Audio Manager
- [ ] **Más niveles** - Level design
- [ ] **Build & Deploy** - WebGL / Windows

## 🛠️ Tecnologías / Paquetes Usados

| Paquete | Versión | Uso |
|---------|---------|-----|
| Universal RP (URP) | 14.x | Renderizado 2D, luces |
| Input System | 1.7+ | Controles modernos |
| TextMesh Pro | 3.0+ | UI Text |
| Cinemachine | 2.9+ | Cámara (pendiente) |
| 2D Animation | 7.x | Sprite rigging (pendiente) |

## 📦 Cómo Abrir el Proyecto

1. **Requisitos:** Unity Hub + Unity 2022.3 LTS o superior
2. Clonar: `git clone https://github.com/Shaggy1789/Suprise_Gwen.git`
3. Abrir en Unity Hub → "Add project" → Seleccionar carpeta `Spider_gwen`
4. Unity importará paquetes automáticamente (puede tardar unos minutos)

## 🎨 Assets & Créditos

- **Sprites Spider Gwen:** Placeholder / Indie assets (reemplazar con assets finales)
- **TextMesh Pro:** Incluido en paquete Unity
- **URP 2D Template:** Basado en template oficial Unity

## 📝 Licencia

Proyecto personal / educativo. Assets de Spider Gwen © Marvel Comics.

---

*Última actualización: Diciembre 2026*