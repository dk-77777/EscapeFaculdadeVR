"""Depois da aula. Original 64-second loop in D Phrygian. Python 3 and NumPy."""
from pathlib import Path
import wave
import numpy as np

out = Path(__file__).resolve().parents[2] / 'EscapeFaculdadeVR/Assets/_EscapeFaculdade/Audio/Campus'
rng = np.random.default_rng(1606)
sr = 24000
pi = np.pi*2
mix = np.zeros((sr*64, 2))
def time(seconds):
    return np.arange(int(sr*seconds))/sr

def add(when, signal, pan=0):
    index = round(when*sr) % len(mix)
    x = signal[:,None] * np.sqrt([[1-pan,1+pan]])
    length = min(len(x),len(mix)-index)
    mix[index:index+length] += x[:length]
    mix[:len(x)-length] += x[length:]

def hz(note):
    return 440 * 2**((note-69)/12)

def bell(at, note, amp, pan):
    t = time(7)
    for k,weight in enumerate([1,.39,.23,.09,.028,.035]):
        phase = pi*hz(note)*(k+1)*(1+.00054*k*k)*t
        wavelet = np.sin(phase+.06*np.sin(pi*1.7*t)) + .54*np.sin(phase*1.002)
        env = (1-np.exp(-t*240))*np.exp(-t*(1.06+k*.45))
        add(at,amp*weight*env*wavelet,pan)

# Two old piano strings beating against one another, answered by a glass chime.
for bar,notes in enumerate([(62,69,63),(58,65,64),(55,62,63),(57,60,58),
                             (62,69,75),(58,65,63),(51,58,62),(45,52,57)]):
    start = 8*bar
    for beat,n in enumerate(notes):
        bell(start+[.11,2.62,4.035][beat],n,[.19,.103,.125][beat],[-.24,.42,-.13][beat])
    if bar in [1,4,6]: bell(start+6.5,notes[0]+24,.046,.54)
    # Muted string ensemble with independent vibrato and swells.
    t = time(12)
    for pitch in [26,38,notes[0]-12,notes[1]-12]:
        for detune in [-.002,.001]:
            f=hz(pitch)*(1+detune)
            phase=pi*f*t+.15*np.sin(pi*t*rng.uniform(3,4))+.7*np.sin(pi*t*.23)
            pad=sum(np.sin(phase*k+rng.uniform(0,6))/k**1.7 for k in range(1,7))
            add(start-2,pad*np.sin(np.pi*t/12)**2*(.068 if pitch<40 else .033),np.sign(detune)*.45)
    # Fingertaps and two off-beat bass impulses.
    for j in range(4):
        t=time(1)
        at=start+j*2
        for lag,power in [(0,.22),(.31,.088)]:
            add(at+lag,power*np.sin(pi*(49*t-1.28*np.exp(-32*t)))*np.exp(-7*t)*(1-np.exp(-t*90)))
        add(at+1.51,.035*(np.sin(pi*t*824)+rng.normal(size=len(t))*.6)*np.exp(-52*t),.6*(-1)**j)

# A reversed metallic swell leads back into each alternate phrase.
for at in [15.91,31.92,47.93,63.95]:
    t=time(5)
    swell=sum(np.sin(pi*f*t+rng.uniform(0,6)) for f in [146.7,218,293,311.2,438.2,604.1])
    add(at-5,.021*swell*np.exp((t-5)*.86)*np.minimum(1,(5-t)*16),-.36)
for d,gain in [(.207,.16),(.337,.118),(.593,.086),(.906,.064),(1.417,.038)]:
    mix+=gain*np.roll(mix[:,::-1],round(d*sr),axis=0)

def save(file,x):
    x=np.tanh(x*1.22)
    x*=.885/np.max(np.abs(x))
    print(file, np.round(20*np.log10(np.mean(x*x)**.5),1),'dBFS rms')
    with wave.open(str(out/(file+'.wav')),'wb') as w:
        w.setparams((2,2,sr,0,'NONE',''))
        w.writeframes((x*32767).astype('<i2').tobytes())
save('DepoisDaAula',mix)
mix=np.zeros((sr*4,2))
t=time(3.95)
for f in [46,73.42,110,146.83,155.56,215.8]:
    add(0,.19*np.sin(pi*(f*t-1.8*np.exp(-17*t)))*np.exp(-1.53*t)*(1-np.exp(-130*t)),rng.uniform(-.57,.57))
save('CorteDeLuz',mix)
