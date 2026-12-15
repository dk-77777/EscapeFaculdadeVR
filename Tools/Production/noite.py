from pathlib import Path
import wave, numpy as np
dst=Path("Assets/Resources/Noite")
dst.mkdir(exist_ok=True, parents=True)
rate=22050
rng=np.random.default_rng(1204)
def write(name,y):
    y=y/max(abs(y))*.61
    with wave.open(str(dst/(name+'.wav')),'wb') as f:
        f.setparams((1,2,rate,0,'NONE','NONE'))
        f.writeframes((y*32767).astype('<i2').tobytes())
t=np.arange(2*rate)/rate
pi=np.pi
def ring(f,t,d):
    return np.sin(2*pi*f*t)*np.exp(-np.maximum(0,t)*d)*np.clip(t*220,0,1)
def noise(n):
    x=np.convolve(rng.normal(size=len(t)),np.ones(n)/np.sqrt(n),'same')
    return x
def tap(x):
    return ring(86,x,14)+.5*ring(122,x,12)+.32*noise(38)*np.exp(-((x-.04)/.055)**2)
write("AndarSuperior",sum(tap(t-a)*k for a,k in [(.12,.85),(.65,1), (1.32,.58)]))
write("PortaDistante",tap(t-.46)+.20*ring(586,t-.14,12)+.23*ring(293,t-.52,5))
write("Cadeira",noise(18)*np.sin(np.clip((t-.2)*pi/1.12,0,pi))**2*(.25+.12*np.sin(58*t))+.25*tap(t-1.28)+.18*np.sin(2*pi*(215*t+8*t**2)+3*np.sin(21*t))*np.exp(-((t-.75)/.29)**2))
write("Rele",(ring(1322,t-.12,80)+ring(646,t-.14,32)+ring(724,t-.31,6)*.19+noise(3)*.31*np.exp(-((t-.126)/.008)**2))[:rate])
write("Estatica",(noise(3)-noise(16)*.4)[:rate]*np.exp(-((t[:rate]-.23)/.14)**2)*(.6+.42*np.sin(44*t[:rate])))
# Integral cycles on all partials, including slow amplitude modulation.
t=np.arange(12*rate)/rate
for i,freq in enumerate([[73.5,110,146.75],[164.75,220.25,329.5],[293.5,440,466.25]]):
    write("Camada"+str(i+1),sum(np.sin(2*pi*t*f + .75*np.sin(2*pi*t/6))*(.52+.47*np.sin(2*pi*t*(j+1)/12+j*1.7)) for j,f in enumerate(freq)))
