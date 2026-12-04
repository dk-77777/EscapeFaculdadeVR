"""Synthesize the original campus audio with a deterministic seed."""
from pathlib import Path
import wave

import numpy as np

RATE = 24000
OUT = Path(__file__).resolve().parents[2] / "EscapeFaculdadeVR/Assets/_EscapeFaculdade/Audio/Campus"
RNG = np.random.default_rng(12403)


def timebase(seconds):
    return np.arange(round(seconds * RATE)) / RATE


def noise(t, low, high):
    # Integral FFT bins give periodic noise, including continuity at loop boundaries.
    spectrum = np.fft.rfft(RNG.normal(size=len(t)))
    freqs = np.fft.rfftfreq(len(t), 1 / RATE)
    spectrum[(freqs < low) | (freqs > high)] = 0
    band = np.fft.irfft(spectrum, n=len(t))
    return band / np.std(band)


def envelope(t, attack, release):
    return np.minimum(1, t / attack) * np.minimum(1, (t[-1] - t) / release)


def tone(t, hz):
    return np.sin(2 * np.pi * hz * t)


def save(name, data, peak):
    pcm = np.round(data * (32767 * peak / np.max(np.abs(data)))).astype("<i2")
    with wave.open(str(OUT / f"{name}.wav"), "wb") as clip:
        clip.setparams((1, 2, RATE, len(pcm), "NONE", "not compressed"))
        clip.writeframes(pcm.tobytes())
    return float(np.max(np.abs(np.diff(np.r_[pcm.astype(float), pcm[0]]))) / 32768)


def motif(name, notes, spacing, peak):
    data = np.zeros(round((len(notes) * spacing + .10) * RATE))
    for i, hz in enumerate(notes):
        t = timebase(spacing + .10)
        offset = round(i * spacing * RATE)
        voice = (tone(t, hz) + .19 * tone(t, hz * 2)) * envelope(t, .012, .11)
        data[offset:offset + len(t)] += voice * np.exp(-t * 4)
    save(name, data, peak)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    t = timebase(8)
    loop_specs = {
        "VentilacaoLab": (61, 130, 850, .39),
        "Corredor": (72, 85, 530, .22),
        "Biblioteca": (49, 55, 380, .12),
        "SalaProfessor": (60, 93, 640, .49),
        "Refeitorio": (86, 190, 1650, .27),
        "Patio": (41, 220, 1960, .08),
    }
    for name, (hz, low, high, hum) in loop_specs.items():
        breeze = noise(t, low, high) * (.68 + .32 * tone(t, .25))
        motor = tone(t, hz) + .24 * tone(t, hz * 2) + .16 * tone(t, hz + .25)
        step = save(name, .25 * breeze + hum * motor, .30)
        print(f"{name}: loop máximo delta {step:.5f}")
    for name, root, pulse in (("Suspense", 87, .25), ("Perseguicao", 98, 1.25)):
        pad = tone(t, root) + .36 * tone(t, root * 1.5) + .15 * tone(t, root * 2)
        save(name, pad * (.61 + .39 * tone(t, pulse)) + .08 * noise(t, 105, 420), .37)

    for name, notes, spacing in (
        ("Unlock", (392, 587), .11), ("Denied", (262, 196), .13),
        ("Card", (494, 659, 784), .10), ("Victory", (392, 494, 587, 784), .18),
        ("Defeat", (294, 220, 196), .19), ("Aviso", (330, 294), .20),
        ("Keypad", (630,), .06),
    ):
        motif(name, notes, spacing, .43 if name == "Victory" else .33)

    for name, duration, low, high, body, release in (
        ("Porta", .62, 105, 950, 112, .27),
        ("Gaveta", .31, 150, 1380, 155, .14),
        ("Papel", .32, 520, 4600, 0, .19),
        ("PassoA", .24, 85, 1120, 96, .17),
        ("PassoB", .24, 95, 1380, 113, .16),
    ):
        t = timebase(duration)
        friction = noise(t, low, high) * (.7 + .3 * tone(t, 8))
        transient = .8 * tone(t, body) * np.exp(-t * 15)
        save(name, (friction + transient) * envelope(t, .018, release), .40)


if __name__ == "__main__":
    main()
