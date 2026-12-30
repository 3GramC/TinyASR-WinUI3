# VoiceToText

A Windows desktop application (WinUI 3, C#) that converts audio files into
plain text using the TinyASR speech recognition model, and exports the result
to a `.txt` file.

## Features

- Supports common audio formats: MP3, WAV, FLAC, M4A, AAC, OGG, Opus, AIFF, WebM.
- Drag & drop or file picker input.
- Persian (`fa`) language recognition by default.
- Saves recognized text as UTF-8 `.txt` file.
- Offline mode support (after the model has been downloaded once).

## Requirements

- Windows 10 version 1809 (build 17763) or later / Windows 11
- .NET SDK (compatible with the project's target framework)
- Visual Studio 2026 with **Windows App SDK** workload
- Architecture: x64

## Getting started

1. Clone the repository.
2. Open `VoiceToText.sln` in Visual Studio.
3. Restore NuGet packages (right-click solution → Restore NuGet Packages).
4. Set the startup project to `VoiceToText (Package)`.
5. Build and run.

On first launch, the recognition model is downloaded automatically from
Hugging Face. An internet connection is required for that first run.

## Project structure

- `Models/` — plain data types shared across layers.
- `Core/Abstractions/` — service contracts.
- `Core/Audio/` — audio file validation.
- `Core/Export/` — `.txt` export.
- `Core/Transcription/` — TinyASR integration and model management.
- `Infrastructure/` — file picker, settings persistence, converters, UI helpers.
- `ViewModels/` — MVVM view models.
- `Views/` — WinUI 3 pages.

## Usage

1. Choose an audio file (or drag & drop it onto the drop area).
2. Click **Transcribe**.
3. Wait for the recognized text to appear.
4. Click **Save as TXT...** to export the text.

## License

This project is licensed under the GNU General Public License v3.0 or later
(GPL-3.0-or-later).

It uses TinyASR, which is also licensed under GPL-3.0-or-later.
See the LICENSE file for the full license text.