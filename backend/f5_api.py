import os
import sys

# --- FIX FFMPEG PATH FOR WINDOWS ---
ffmpeg_winget_path = r"C:\Users\filmz\AppData\Local\Microsoft\WinGet\Packages\Gyan.FFmpeg_Microsoft.Winget.Source_8wekyb3d8bbwe\ffmpeg-8.1.1-full_build\bin"
if os.path.exists(ffmpeg_winget_path):
    os.environ["PATH"] += os.pathsep + ffmpeg_winget_path
    if hasattr(os, 'add_dll_directory'):
        try:
            os.add_dll_directory(ffmpeg_winget_path)
        except Exception:
            pass

import torch
import torchaudio
import tempfile
from flask import Flask, request, send_file, jsonify
from flask_cors import CORS

# Add f5_tts to path if needed, or just import
try:
    from f5_tts.model import DiT
    from f5_tts.infer.utils_infer import load_model, load_vocoder, infer_process
except ImportError:
    print("F5-TTS not found. Ensure it is installed in this environment.")
    sys.exit(1)

app = Flask(__name__)
CORS(app)

# Global variables for model and vocoder
model = None
vocoder = None

def init_model(ckpt_path, vocab_file):
    global model, vocoder
    print(f"Loading F5-TTS model from {ckpt_path} using vocab {vocab_file}...")
    device = "cuda" if torch.cuda.is_available() else "cpu"
    print(f"Using device: {device}")
    
    try:
        vocoder = load_vocoder()
        
        # Default F5-TTS config
        model_cfg = dict(dim=1024, depth=22, heads=16, ff_mult=2, text_dim=512, conv_layers=4)
        
        model = load_model(
            model_cls=DiT,
            model_cfg=model_cfg,
            ckpt_path=ckpt_path,
            vocab_file=vocab_file,
            device=device
        )
        print("Model loaded successfully!")
    except Exception as e:
        print(f"Error loading model: {e}")
        model = None

@app.route('/generate', methods=['POST'])
def generate_audio():
    if model is None:
        return jsonify({"error": "Model not loaded properly."}), 500
        
    data = request.json
    if not data:
        return jsonify({"error": "No JSON data provided."}), 400
        
    gen_text = data.get("text", "")
    ref_audio_path = data.get("ref_audio_path", "")
    ref_text = data.get("ref_text", "")
    
    if not gen_text:
        return jsonify({"error": "No text provided to generate."}), 400
        
    if not ref_audio_path or not os.path.exists(ref_audio_path):
        return jsonify({"error": f"Reference audio not found at {ref_audio_path}"}), 400
        
    print(f"Generating audio for text: {gen_text[:50]}...")
    print(f"Using reference: {ref_audio_path} | Ref Text: {ref_text}")
    
    try:
        # Generate audio using F5-TTS infer_process
        final_wave, final_sample_rate, final_spect = infer_process(
            ref_audio=ref_audio_path,
            ref_text=ref_text,
            gen_text=gen_text,
            model_obj=model,
            vocoder=vocoder,
            speed=1.0,
            cross_fade_duration=0.15
        )
        
        temp_dir = tempfile.gettempdir()
        out_path = os.path.join(temp_dir, "f5_out.wav")
        
        if len(final_wave.shape) == 1:
            final_wave = torch.tensor(final_wave).unsqueeze(0)
        else:
            final_wave = torch.tensor(final_wave)
            
        torchaudio.save(out_path, final_wave, final_sample_rate)
        
        return send_file(out_path, mimetype="audio/wav")
        
    except Exception as e:
        import traceback
        traceback.print_exc()
        return jsonify({"error": str(e)}), 500

if __name__ == '__main__':
    base_dir = r"C:\Users\filmz\Downloads\ThaiTTS\ThaiTTS"
    ckpt = os.path.join(base_dir, "mega_f5_last.safetensors")
    vocab = os.path.join(base_dir, "mega_vocab.txt")
    
    init_model(ckpt, vocab)
    
    app.run(host='127.0.0.1', port=5050, debug=False)
