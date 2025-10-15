from flask import Flask, jsonify
import json
import os

app = Flask(__name__)
DATA_PATH = os.path.join("data", "player.json")

@app.route('/game')
def get_game_data():
    try:
        with open(DATA_PATH, "r", encoding="utf-8") as f:
            data = json.load(f)
        return jsonify(data)
    except Exception as e:
        return jsonify({"error": str(e)})

@app.route('/')
def home():
    return "Stardew Companion Server is running."

if __name__ == '__main__':
    print("Server berjalan di http://0.0.0.0:5001/game")
    app.run(host='0.0.0.0', port=5001)