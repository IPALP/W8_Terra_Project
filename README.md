# Border Booth

A 3D first-person border checkpoint game made in Unity for **Hack Club Terra (week 8)**.

You sit in a small booth at a Central European border crossing in the late 1980s. People walk up to your window one by one and hand you their papers. Read them, stamp them **APPROVED** or **DENIED**, and hand them back.

Inspired by *Papers, Please*, with its own setting, documents and 3D desk where you physically pick up papers and stamps.
<img width="3822" height="2116" alt="Screenshot 2026-12-14 at 15 16 34" src="https://github.com/user-attachments/assets/647ae73e-ae98-4242-8eb0-b646cb651550" />
<img width="3814" height="2108" alt="Screenshot 2026-12-14 at 15 16 31" src="https://github.com/user-attachments/assets/cfe2071e-d106-48b0-a899-8820f1ffe389" />

## How to play

| Control | Action |
| --- | --- |
| Mouse | Look around the booth |
| Left click | Pick up a document / pick up a stamp / stamp a document |
| Left click on RETURN | Hand the documents back |
| Right click | Put down what you're holding |
| Esc | Free the mouse cursor |

1. Wait for someone to walk up to the window. Their passport appears on your desk.
2. Click the passport to hold it up and read it.
3. Pick up the green (approve) or red (deny) stamp and click the passport to stamp it.
4. Click the RETURN tray. Approved people go through the gate, denied people turn back.

## Features so far

- Seated first-person camera with limited mouse look
- Click system built on an `IInteractable` interface, so every clickable object handles its own click
- Documents you can pick up and inspect, and stamps that leave a mark exactly where you click
- Randomly generated people: name, country, passport number, birth date and expiry date
- A queue of people who walk up, wait, and leave through the right exit
- Low-poly booth props modeled in Blender: desk, chair, desk lamp, cup with pen, books, stamp

## Play it

- **itch.io:** https://ipalp.itch.io/w8-border-booth
- **From source:** open the project in **Unity 6.2 (6000.2.13f1)**, open `Assets/Scenes/Booth`, and press Play.

## How it was built

- **Engine:** Unity 6.2 with the Universal Render Pipeline (URP)
- **Code:** C#, written by hand while learning; scripts are in `Assets/Scripts`
- **3D models:** Blender, exported as FBX
- **Text on documents:** TextMeshPro

| Script | What it does |
| --- | --- |
| `BoothCamera` | Seated mouse look with yaw/pitch limits |
| `Interactor` | Raycasts from the crosshair and tells clicked objects they were clicked; tracks what you're holding |
| `IInteractable` | Interface every clickable object implements |
| `Document` | A paper you can pick up, inspect and stamp |
| `Stamp` | Approve/deny stamp that places a mark on a document |
| `EntrantData` | Plain data class for one person |
| `EntrantGenerator` | Builds random people from name and country lists |
| `PassportView` | Writes a person's data onto the passport |
| `Entrant` | Walks a person to a point and reports when they arrive |
| `BoothManager` | Runs the queue: spawns people and documents, handles returning papers |
| `ReturnSlot` | The tray you click to hand documents back |

## What's next

- Entry permits and randomly broken documents (expired dates, wrong names, banned countries)
- A rule checker and citations when you make the wrong call
- Days with new rules, a clock, and an end-of-day pay screen
