"""Render original ReTropica score, field ambience and sound cues without samples."""
from pathlib import Path
import wave
import numpy as np

RATE = 32000
DEST = Path(__file__).resolve().parents[2] / "Assets" / "Audio" / "Presentation"
RNG = np.random.default_rng(321477)

def timeline(seconds):
    return np.arange(round(seconds * RATE)) / RATE

def frequency(note):
    return 440 * 2 ** ((note - 69) / 12)

def tone(note, seconds, style="pluck"):
    t = timeline(seconds)
    f = frequency(note)
    sin = lambda k: np.sin(2 * np.pi * f * k * t)
    if style == "pad":
        envelope = np.minimum(t / .38, 1) * np.minimum((seconds - t) / .49, 1)
        return envelope * (.56 * sin(1) + .21 * np.sin(2 * np.pi * (f + .7) * t) + .09 * sin(2))
    if style == "soft":
        envelope = np.minimum(t / .016, 1) * np.exp(-t * 5.2)
        return envelope * (.78 * sin(1) + .17 * sin(2) + .11 * sin(3))
    transient = np.exp(-t * 21)
    envelope = np.minimum(t / .0045, 1) * np.exp(-t * 3.3)
    return envelope * (.65 * sin(1) + .17 * sin(2.001) + .11 * sin(3.01) + .095 * transient * sin(4.03))

def write(name, signal, peak=None):
    DEST.mkdir(exist_ok=True, parents=True)
    if peak is not None:
        signal = signal * (peak / max(np.max(np.abs(signal)), 1e-6))
    if signal.ndim == 1:
        signal = signal[:, None]
    values = (np.clip(signal, -1, 1) * 32760).astype("<i2")
    with wave.open(str(DEST / f"{name}.wav"), "wb") as out:
        out.setnchannels(values.shape[1])
        out.setsampwidth(2)
        out.setframerate(RATE)
        out.writeframes(values.tobytes())

def stereo_layer(canvas, signal, start, gain, pan):
    ix = (round(start * RATE) + np.arange(len(signal))) % len(canvas)
    canvas[ix, 0] += signal * gain * np.sqrt((1 - pan) * .5)
    canvas[ix, 1] += signal * gain * np.sqrt((1 + pan) * .5)

def band(seconds, low, high):
    count = round(seconds * RATE)
    hz = np.fft.rfftfreq(count, 1 / RATE)
    low_cut = 1 - np.exp(-(hz / low) ** 2)
    high_cut = np.exp(-((hz / high) ** 1.8))
    shape = low_cut * high_cut / np.sqrt(np.maximum(hz, low))
    faze = RNG.uniform(0, 2 * np.pi, len(hz))
    signal = np.fft.irfft(shape * np.exp(1j * faze), n=count)
    return signal / max(signal.std(), 1e-6)

def score():
    beat = .64
    bars = 16
    music = np.zeros((round(bars * beat * 4 * RATE), 2))
    chords = [
        (53, 57, 60, 64), (50, 57, 60, 65), (46, 53, 57, 60), (48, 55, 57, 62),
        (53, 57, 60, 67), (52, 57, 60, 64), (50, 57, 62, 65), (48, 55, 60, 64),
        (46, 53, 57, 65), (48, 55, 60, 67), (53, 57, 60, 64), (50, 57, 60, 65),
        (43, 50, 53, 57), (46, 53, 60, 64), (48, 55, 57, 62), (48, 55, 60, 64),
    ]
    melody = [
        [(0, 69), (1.5, 72), (2.5, 76)], [(0, 74), (2, 69), (3, 67)],
        [(0.5, 65), (1.5, 69), (3.0, 72)], [(0, 67), (2.5, 62)],
        [(0, 65), (1, 67), (2.5, 69)], [(0, 72), (1.5, 76), (3, 72)],
        [(0, 69), (2, 74), (3, 72)], [(0.5, 67), (2.5, 64)],
        [(0, 65), (1, 69), (2.5, 77)], [(0, 76), (2.5, 74)],
        [(0.5, 72), (1.5, 69), (3.0, 65)], [(0, 67), (2, 69)],
        [(1, 70), (2.5, 74)], [(0, 77), (1.75, 76), (3.25, 72)],
        [(0, 74), (1.5, 67), (2.75, 62)], [(0.5, 64), (2.5, 67)],
    ]
    for i, (chord, phrase) in enumerate(zip(chords, melody)):
        start = i * 4 * beat
        for j, pitch in enumerate(chord[1:]):
            stereo_layer(music, tone(pitch, beat * 4.4, "pad"), start, .011, (j - 1) * .35)
        for n, natural_pan in [(0, -.38), (1, .37), (2, -.26), (3, .30)]:
            pulse = n + (.49 if n % 2 else 0)
            stereo_layer(music, tone(chord[(n + 2) % 4], 1.3, "soft"), start + pulse * beat, .046, natural_pan)
        stereo_layer(music, tone(chord[0] - 12, 1.52, "soft"), start, .108, -.02)
        stereo_layer(music, tone(chord[0], 1.0, "soft"), start + 2.8 * beat, .03, .23)
        for onset, pitch in phrase:
            stereo_layer(music, tone(pitch, 1.30), start + onset * beat, float(RNG.uniform(.071, .096)), -.09)
        if i % 2 == 0:
            breath = timeline(.24)
            brush = (band(.24, 500, 2900) * np.exp(-breath * 26) * np.minimum(breath / .019, 1))
            stereo_layer(music, brush, start + 2 * beat, .009, .47)
    left, right = music.T.copy()
    music[:, 0] += .19 * np.roll(right, int(RATE * .17)) + .10 * np.roll(left, int(RATE * .32))
    music[:, 1] += .20 * np.roll(left, int(RATE * .145)) + .10 * np.roll(right, int(RATE * .28))
    write("Morning_on_the_Island", music, .57)

def pointed_chirp(seconds, start_hz, end_hz):
    t = timeline(seconds)
    pitch = start_hz + (end_hz - start_hz) * (t / seconds) ** .68 + 75 * np.sin(2 * np.pi * 18 * t)
    phase = 2 * np.pi * np.cumsum(pitch) / RATE
    window = np.sin(np.pi * t / seconds) ** 1.75
    return (np.sin(phase) + .13 * np.sin(phase * 1.99)) * window

def ambience():
    duration = 18
    t = timeline(duration)
    forest = np.zeros((len(t), 2))
    wind = .63 + .24 * np.sin(2 * np.pi * t / duration + .91)
    for k in range(2):
        forest[:, k] = (.028 * band(duration, 180, 1200) + .008 * band(duration, 990, 4200)) * wind
    for start, pan, high in [(1.3, -.63, 2890), (5.1, .46, 3390), (10.5, -.4, 2580), (14.6, .64, 2990)]:
        for j in range(2):
            stereo_layer(forest, pointed_chirp(.14 + j * .03, high, high - 710 + j * 120), start + j * .265, .088, pan)
    write("Forest_Air", forest, .34)
    river = np.column_stack([.025 * band(duration, 190, 3400) + .021 * band(duration, 70, 900) for _ in range(2)])
    for i in range(2):
        river[:, i] *= .78 + .11 * np.cos(2 * np.pi * t / duration + i)
    write("River_Flow", river, .29)
    coast = np.column_stack([.035 * band(duration, 65, 610) + .017 * band(duration, 460, 2700) for _ in range(2)])
    for i in range(2):
        coast[:, i] *= .63 + .23 * np.sin(2 * np.pi * t / duration * 3 + i * .21) + .08 * np.sin(2 * np.pi * t / duration * 7)
    write("Coastal_Swash", coast, .34)

def click(name, seconds, note, band_range, damp):
    t = timeline(seconds)
    low, high = band_range
    texture = band(seconds, low, high)
    envelope = np.minimum(t / .004, 1) * np.minimum((seconds-t)/.012, 1) * np.exp(-t * damp)
    core = .42 * np.sin(2 * np.pi * frequency(note) * t) + .38 * texture
    write(name, core * envelope, .60)

def phrase(name, notes, spacing, duration, peak):
    snd = np.zeros(len(timeline(duration)))
    for i, pitch in enumerate(notes):
        ix = round(i * spacing * RATE)
        envelope = tone(pitch, duration - i * spacing, "soft")
        envelope *= np.minimum(1, (len(envelope) - np.arange(len(envelope))) / (.04 * RATE))
        snd[ix:ix+len(envelope)] += envelope * (1 - i * .035)
    write(name, snd, peak)

if __name__ == "__main__":
    score()
    ambience()
    click("UI_Tap", .12, 75, (900, 3500), 36)
    click("Footstep_A", .23, 38, (210, 1710), 24)
    click("Footstep_B", .24, 44, (180, 2050), 25)
    click("Work_Hammer", .19, 53, (360, 2380), 29)
    click("Work_Clear", .34, 45, (420, 1700), 14)
    phrase("Scan_Pulse", [65, 71], .08, .36, .40)
    phrase("Scan_Clear", [76, 81], .085, .42, .48)
    phrase("Scan_Blocked", [60, 55], .10, .41, .44)
    phrase("Repair_Confirmed", [60, 65, 69], .09, .56, .48)
    phrase("Restoration_Complete", [65, 69, 72, 76], .115, 1.23, .49)
    phrase("Environmental_Risk", [60, 57, 55], .16, .79, .45)
    print("Wrote", len(list(DEST.glob("*.wav"))), "original audio assets")
