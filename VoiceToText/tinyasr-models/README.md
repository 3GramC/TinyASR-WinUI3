# TinyASR Model Files

This folder is intentionally **excluded from Git** because the model files are large
binary assets (about 250–260 MB in total for the supported languages).

## Required files

Place the downloaded files directly in this folder (`tinyasr-models/`), next to
`VoiceToText.csproj`. The file names must match exactly:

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

`silero_vad.onnx.gz` and `tinylid.bin.gz` are shared helpers. `tinylid.bin.gz` is
only needed when the user selects **Auto-detect** in the language dropdown.

## Where to download

Download the files from the official TinyASR model repository on Hugging Face:

```text
https://huggingface.co/TelegramMessenger/TinyASR/tree/main/models