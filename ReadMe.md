# TinyASR-WinUI3

A native Windows desktop application bringing Telegram's TinyASR speech recognition
engine to WinUI 3, with offline file transcription and real-time microphone
recognition. Recognition results can be exported as a `.txt` file.

![App screenshot](Docs/screenshot.svg)

## Features

- **File transcription** — drag & drop an audio file (or browse for it) and transcribe it.
- **Realtime transcription** — click the microphone button and your speech is
  transcribed live, with partial results updating while you speak.
- **13 languages + auto-detect** — English, Persian, German, French, Russian,
  Ukrainian, Spanish, Italian, Portuguese, Chinese, Japanese, Korean, plus automatic
  language detection (TinyLID).
- **Fully offline** — recognition models are shipped beside the app; nothing is
  downloaded at runtime and no internet connection is needed after setup.
- **Modern Windows 11-style UI** — sidebar with language selector and microphone,
  drag-and-drop input area, transcription editor with line numbers, status bar.
- **Supported audio formats** — MP3, WAV, FLAC, M4A, AAC, OGG, Opus, AIFF, WebM.
- **UTF-8 `.txt` export.**

> **Note on Auto-detect:** TinyLID (`tinylid.bin.gz`) only *identifies* the spoken
> language. The speech recognition model pack for that language is still required —
> e.g. if Persian is auto-detected, the `en-fa` model pack must be present. You can
> simply keep all packs you might need alongside `tinylid.bin.gz`.

## Requirements

- Windows 10 version 1809 (build 17763) or later / Windows 11
- .NET 10 SDK
- Visual Studio 2026 or newer with the **Windows App SDK** workload
- Architectures: x86, x64, ARM64

## Getting started

1. Clone the repository.
2. **Download the TinyASR model files** (see the table below) and place them in
   `VoiceToText/tinyasr-models/`. This folder is excluded from Git because the model
   files are large (~250–260 MB in total).
3. Open `VoiceToText.slnx` in Visual Studio.
4. Restore NuGet packages (right-click solution → Restore NuGet Packages).
5. Build and run.

### Model files

Download the files from the official TinyASR model repository on Hugging Face
(<https://huggingface.co/TelegramMessenger/TinyASR/tree/main/models>) and place them
directly in `tinyasr-models/`, next to `VoiceToText.csproj`. File names must match
exactly:

| File name | Languages covered |
|---|---|
| `en-fa.tzf.gz` | English, Persian |
| `en-ru-uk.tzf.gz` | English, Russian, Ukrainian |
| `fr-de.tzf.gz` | French, German |
| `en-es-it-pt.tzf.gz` | English, Spanish, Italian, Portuguese |
| `zh.tzf.gz` | Chinese |
| `ja.tzf.gz` | Japanese |
| `ko.tzf.gz` | Korean |
| `silero_vad.onnx.gz` | Voice activity detection (VAD), shared |
| `tinylid.bin.gz` | Automatic language detection (TinyLID), shared |

`silero_vad.onnx.gz` and `tinylid.bin.gz` are shared helper files; `tinylid.bin.gz`
is only required when **Auto-detect** is selected in the language dropdown. You only
need the pack(s) for the language(s) you actually use, plus the shared files.

## Usage

### Transcribing an audio file

1. Pick a language (or **Auto-detect**) in the sidebar.
2. Drag & drop an audio file onto the input area, or click **Choose a File**.
3. Click **Transcribe**.
4. The recognized text appears in the editor — edit it if needed and click **Save**
   to export it as a `.txt` file.

### Realtime (microphone) transcription

1. Pick a language (or **Auto-detect**) in the sidebar.
2. Click the circular microphone button to start listening.
3. Speak — the recognized text appears live in the realtime output area.
4. Click the microphone button again to stop.

## Audio decoding

- **File transcription:** audio decoding of the supported formats (MP3, WAV, FLAC,
  M4A, AAC, OGG, Opus, AIFF, WebM) is handled **inside the Telegram.TinyASR.Net
  library itself** — files are passed to `TranscribeFileAsync` as-is, so no FFmpeg or
  external decoder is needed.
- **Realtime transcription:** [NAudio](https://github.com/naudio/NAudio) captures the
  microphone at 16 kHz mono 16-bit PCM; a small built-in `AudioFormatConverter`
  (channel down-mix + linear resampling) then converts it to the mono float PCM
  format TinyASR expects.

## Project structure

- `Features/RealtimeTranscription/` — realtime microphone capture (NAudio) and
  streaming recognition.
- `Views/Controls/` — reusable UI controls (sidebar, audio input, transcription
  editor, realtime output).
- `ViewModels/` — MVVM view models.
- `Core/Abstractions/` — service contracts.
- `Core/Audio/` — audio file validation.
- `Core/Transcription/` — TinyASR integration and model management.
- `Core/Export/` — `.txt` export.
- `Infrastructure/` — file picker, settings persistence, dispatcher helper.
- `Converters/` — XAML value converters.
- `Models/` — shared data types (language catalog, settings, results).
- `Docs/` — documentation assets (screenshot).
- `tinyasr-models/` — local TinyASR model files (not committed to Git).

## Tech stack

- WinUI 3 / Windows App SDK 2.7.2
- CommunityToolkit.Mvvm 8.3.2
- Telegram.TinyASR.Net 1.3.1 — recognition engine **and built-in audio decoding**
  for file transcription (no FFmpeg required)
- NAudio 2.2.1 — microphone capture and PCM conversion for realtime transcription

## License

This project is licensed under the GNU General Public License v3.0 or later
(GPL-3.0-or-later).

It uses TinyASR, which is also licensed under GPL-3.0-or-later.
See the LICENSE file for the full license text.
