# Eco Remediation Tycoon

An iOS environmental remediation management game inspired by RollerCoaster Tycoon.

## How to Test Play Right Now

1. Pull the latest code (`git pull` or GitHub Desktop → Pull origin).
2. Open the project in Unity.
3. Create an empty scene (File → New Scene).
4. Create an empty GameObject (right-click Hierarchy → Create Empty).
5. Add the **PlayablePrototypeSetup** component to it.
6. Press **Play**.

You will get:
- A green ground plane and camera
- Full UI (date, money, contamination %, time speed buttons, Test button, equipment shop)
- Tutorial panel
- Ability to buy and place equipment (click a shop button, then click the ground)
- Time acceleration that cleans the site over simulated months
- Money rewards as pollution drops
- Level progression (finish one to unlock the next)

### Controls
- Click equipment buttons at the bottom to start placement
- Left-click the ground to place
- Right-click or Esc to cancel
- Use 1x / 4x / 8x buttons to speed time
- Click "Test Pollution" for a contamination reading

## Concept
Players manage polluted sites across multiple levels focusing on air, water, solid waste, oil spills, groundwater, and noise pollution.

Core loop: Test → Place equipment within budget → Speed time → Earn money as pollution drops → Unlock advanced tech → Finish level → Next site.

---
Built with Grok. Ready for Unity testing.
