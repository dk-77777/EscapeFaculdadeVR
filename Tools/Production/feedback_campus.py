"""Create the short campus cues and process the player's Gustavo takes.
Python 3, numpy and miniaudio. No source recordings in the repository.
Run from the Unity project, optionally supplying the recording folder.
"""
from pathlib import Path
import sys
import wave
import numpy as np
import miniaudio as ma

src = Path(sys.argv[1]) if len(sys.argv)>1 else Path.home()/'Downloads'/'Audios - Gustavo'
dest = Path('Assets/_EscapeFaculdade/Audio/Campus')
rate = 32000
rng = np.random.default_rng(4807)


def save(name, samples, peak):
    x = samples * (peak / max(abs(samples)))
    with wave.open(str(dest / (name+'.wav')), 'wb') as w:
        w.setparams((1, 2, rate, 0, 'NONE', 'NONE'))
        w.writeframes(np.rint(x*32767).astype('<i2').tobytes())
    print(name, round(len(x)/rate,2), round(10*np.log10(np.mean(x*x)),1), 'dBFS')


def timeline(duration):
    return np.arange(round(duration*rate))/rate


def ping(t, freq, decay, delay=0, slide=0):
    p = np.maximum(t-delay,0)
    return (1-np.exp(-p*630))*np.sin(2*np.pi*(freq*p+slide*p*p))*np.exp(-p*decay)


def noise(t, width):
    x = np.convolve(rng.normal(size=len(t)),np.ones(width)/np.sqrt(width),'same')
    return x


for n, label in [(9,'Erro1'),(10,'Erro2'),(11,'Erro3'),(8,'Erro4'),
                 (13,'Porta'),(7,'Demora'),(15,'Vazio')]:
    f = next(src.glob(f'Professor_{n:02}_*.mp3'))
    a = np.asarray(ma.decode_file(str(f),nchannels=1,sample_rate=rate).samples,dtype=float)
    a -= a.mean()
    a = a - np.convolve(a, np.ones(325)/325,'same')
    a = np.convolve(a,np.ones(4)/4,'same')
    a = np.tanh(a * 1.8 / max(abs(a)))
    a[:80] *= np.linspace(0,1,80)
    a[-240:] *= np.linspace(1,0,240)
    # Keep the consonants dry, with a short, diffuse tiled hallway tail.
    t = timeline(.43)
    ir = noise(t,6)*np.exp(-t*12)*(t>.032)
    ir *= .046/np.linalg.norm(ir)
    ir[0] = 1
    for delay, gain in [(.026,.14),(.061,.09),(.11,.052),(.178,.03)]:
        ir[int(rate*delay)] += gain
    size = len(a)+len(ir)-1
    voice = np.fft.irfft(np.fft.rfft(a,size)*np.fft.rfft(ir,size),size)
    lead = .21 if label.startswith('Erro') else .07
    save('Professor'+label,np.pad(voice,(int(lead*rate),0)),.72)

t=timeline(.36)
sweep=noise(t,13)*np.exp(-((t-.088)/.052)**2)*.24
shoe=noise(t,34)*np.exp(-((t-.19)/.026)**2)*.27
save('Deslocamento',sweep+shoe+.66*ping(t,147,23,.16,-135)+.11*ping(t,680,19,.04,-610),.47)
t=timeline(.16)
save('TeclaCampus',.26*noise(t,3)*np.exp(-t*166)+ping(t,884,32)+.38*ping(t,440,34)+.23*ping(t,1283,49),.49)
save('Retrocesso',ping(t,710,29,0,-1060)+.6*ping(t,488,34,.045),.44)
t=timeline(.33)
save('Negativa',ping(t,284,15)+.73*ping(t,219,16,.112)+.24*ping(t,567,21),.55)
t=timeline(.48)
save('Aceite',ping(t,586,17)+.91*ping(t,879,12,.094)+.28*ping(t,1172,14,.111),.48)
t=timeline(.58)
save('Credencial',ping(t,734,14)+ping(t,1174,12,.074)+.44*ping(t,1470,13,.123)+.25*noise(t,5)*np.exp(-t*54),.52)
t=timeline(.53)
slide=.26*noise(t,14)*np.exp(-((t-.14)/.112)**2)
latch=.46*noise(t,5)*np.exp(-((t-.313)/.009)**2)
save('Trilho',slide+latch+ping(t,214,40)+.71*ping(t,118,24,.31)+.34*ping(t,714,26,.313),.69)
t=timeline(.85)
save('Fechadura',noise(t,29)*np.sin(np.pi*t/.85)*.16+ping(t,222,30)+.37*ping(t,891,24,.035)+.9*ping(t,91,16,.54)+.5*noise(t,9)*np.exp(-((t-.545)/.015)**2),.73)
t=timeline(.92)
pulse=ping(t,92,21,.011,-106)+.81*ping(t,76,20,.193,-49)+.23*ping(t,151,27,.194)
save('Pulso',pulse,.61)
t=timeline(1.8)
save('BatidaDistante',sum((ping(t,127,13,d,-51)+.28*ping(t,328,16,d)+.42*noise(t,15)*np.exp(-((t-d)/.012)**2))*a for d,a in [(.04,1),(.29,.65),(.94,.95),(1.08,.17)]),.67)
