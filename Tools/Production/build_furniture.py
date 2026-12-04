"""Model the furniture library from the local production reference catalogue."""
from pathlib import Path
import math
import sys

sys.path.insert(0, str(Path(__file__).parent))
from bpy_kit import KitBuilder

root = Path(__file__).resolve().parents[2]
kit = KitBuilder(root, 'Furniture', {
    'Laminate': ((.84,.83,.78,1),0,.38),
    'Graphite': ((.036,.043,.050,1),0,.36),
    'Steel': ((.25,.29,.31,1),.67,.32),
    'Blue': ((.035,.18,.49,1),0,.44),
    'Screen': ((.036,.059,.077,1),0,.28),
    'Paper': ((.85,.74,.36,1),0,.8),
    'BookRed': ((.52,.085,.052,1),0,.7),
    'BookGreen': ((.072,.25,.19,1),0,.7),
    'Leaf': ((.10,.30,.12,1),0,.77),
    'Clay': ((.42,.22,.125,1),0,.62),
})
box, rod, panel, collision = kit.box, kit.rod, kit.rounded_panel, kit.collision


def table(name, width, depth, base, modesty=False):
    kit.begin(name, [collision((0,.742,0),(width,.047,depth))])
    box('Laminate top',(0,.742,0),(width,.047,depth),'Laminate',.012)
    for x in (-width*.5+.13,width*.5-.13):
        for z in (-depth*.5+.11,depth*.5-.11):
            rod('Powder coated leg',(x,.02,z),(x,.717,z),.025,base)
            box('Foot cap',(x,.014,z),(.057,.028,.057),'Graphite')
        box('Cross brace',(x,.645,0),(.043,.038,depth-.18),base)
    box('Rear support',(0,.64,depth*.5-.11),(width-.2,.049,.043),base)
    if modesty:
        box('Modesty panel',(0,.54,depth*.5-.12),(width-.27,.175,.022),'Laminate')


table('LabBench', 3, .75, 'Graphite', True)
table('CanteenTable', 2, .8, 'Steel')
table('StudyTable', 2.4, .8, 'Graphite')
table('OfficeDesk', 2.3, .78, 'Graphite', True)


def chair(name, upholstery, swivel=False, slatted=False):
    kit.begin(name,[collision((0,.43,0),(.42,.08,.40))])
    panel('Shaped seat',(0,.444,0),.43,.40,.044,upholstery,.065,True)
    if slatted:
        for y in (.644,.744,.844):
            panel('Grey horizontal back slat',(0,y,.18),.414,.055,.022,'Steel',.017)
    else:
        panel('Rounded backrest',(0,.715,.18),.414,.31,.045,upholstery,.079)
    for x in (-.176,.176):
        rod('Back upright',(x,.41,.16),(x,.82,.196),.016,'Steel' if slatted else 'Graphite')
    if swivel:
        rod('Gas lift',(0,.095,0),(0,.422,0),.032,'Steel',12)
        for index in range(5):
            angle=index*math.tau/5
            x,z=.24*math.cos(angle),.24*math.sin(angle)
            rod('Five point base',(0,.10,0),(x,.064,z),.021,'Graphite')
            rod('Caster',(x-.025,.047,z),(x+.025,.047,z),.031,'Graphite')
    else:
        for x in (-.165,.165):
            for z in (-.15,.15):
                rod('Splayed leg',(x*1.22,.025,z*1.27),(x,.425,z),.015,'Steel')


chair('BlueLabChair','Blue')
chair('SwivelChair','Graphite',swivel=True)
chair('MetalCanteenChair','Steel',slatted=True)

kit.begin('LabMonitor',[collision((0,.29,0),(.54,.34,.07))])
box('Black monitor housing',(0,.29,0),(.55,.34,.053),'Graphite',.012)
box('Screen panel',(0,.298,-.029),(.513,.285,.006),'Screen',.002)
box('Silver stand',(0,.115,.045),(.075,.204,.051),'Steel',.006)
panel('Weighted stand foot',(0,.016,.039),.267,.195,.025,'Steel',.025,True)
box('Small status light',(.236,.137,-.029),(.018,.006,.004),'Blue',.001)

kit.begin('Keyboard')
box('Keyboard shell',(0,.016,0),(.411,.03,.143),'Graphite',.007)
for row in range(5):
    for col in range(16):
        if row==4 and 5<=col<=10: continue
        box('Key cap',(-.176+col*.0235,.034,-.051+row*.025),(.019,.009,.019),'Graphite',0)
box('Space bar',(0,.034,.049),(.133,.009,.019),'Graphite',0)

kit.begin('Mouse')
panel('Rounded mouse body',(0,.025,0),.065,.115,.042,'Graphite',.03,True)
box('Button seam',(0,.046,-.02),(.003,.002,.044),'Steel',.0004)
rod('Scroll wheel',(-.008,.049,-.013),(.008,.049,-.013),.009,'Graphite')

kit.begin('ComputerTower')
box('Tower shell',(0,.183,0),(.17,.365,.33),'Graphite',.009)
box('Front panel',(0,.183,-.168),(.149,.341,.012),'Steel',.004)
for index in range(7):
    box('Intake vent',(0,.086+index*.013,-.175),(.108,.005,.003),'Graphite',.0006)
box('Status light',(.035,.306,-.176),(.021,.007,.003),'Blue')

kit.begin('CableLoop')
points=[(.21*index/12,.014+.038*math.sin(math.pi*index/12),.048*math.sin(index*.45)) for index in range(13)]
for a,b in zip(points,points[1:]):
    rod('Short cable bend',a,b,.004,'Graphite',6)

kit.begin('WallAC')
box('Curved AC body',(0,.15,0),(.88,.30,.22),'Laminate',.035)
box('Outlet recess',(0,.062,-.107),(.75,.086,.017),'Graphite',.004)
for y in (.04,.069,.091):
    box('Air fin',(0,y,-.119),(.733,.01,.013),'Steel',.001)
box('Status window',(.315,.17,-.112),(.066,.027,.008),'Screen')

kit.begin('Whiteboard')
box('Brushed aluminium frame',(0,.54,0),(1.80,1.08,.048),'Steel',.008)
box('Writing surface',(0,.55,-.027),(1.737,1.009,.014),'Laminate',.003)
box('Marker tray',(0,.042,-.062),(1.35,.027,.105),'Steel',.004)
for x,material in [(-.3,'Blue'),(-.12,'BookRed')]:
    rod('Marker',(x,.066,-.071),(x+.115,.066,-.071),.009,material,8)

kit.begin('Projector')
box('Projector case',(0,.055,0),(.34,.11,.25),'Laminate',.016)
rod('Lens bezel',(.087,.055,-.124),(.087,.055,-.144),.037,'Graphite',14)
rod('Optical element',(.087,.055,-.144),(.087,.055,-.15),.027,'Screen',14)
for index in range(8):
    box('Cooling grille',(-.092+index*.013,.048,-.127),(.005,.051,.004),'Graphite',.0006)

kit.begin('WallFan')
rod('Wall bracket',(0,.235,.104),(0,.238,.008),.049,'Steel',10)
rod('Motor hub',(0,.238,.030),(0,.238,-.095),.061,'Graphite',16)
for radius,z in [(.226,-.112),(.228,-.023),(.164,-.114),(.089,-.114)]:
    rings=[(radius*math.cos(i*math.tau/28),.238+radius*math.sin(i*math.tau/28),z) for i in range(29)]
    for a,b in zip(rings,rings[1:]):
        rod('Wire guard ring',a,b,.004,'Steel',5)
for index in range(10):
    angle=index*math.tau/10
    rod('Guard stay',(0,.238,-.115),(.226*math.cos(angle),.238+.226*math.sin(angle),-.112),.004,'Steel',5)
for index in range(3):
    angle=index*math.tau/3
    blade=[]
    for x,y in [(.037,-.023),(.14,-.045),(.206,-.018),(.191,.044),(.084,.034)]:
        blade.append((x*math.cos(angle)-y*math.sin(angle),.238+x*math.sin(angle)+y*math.cos(angle),-.065))
    kit.mesh('Fan blade',blade,[tuple(range(5)),tuple(reversed(range(5)))],'Graphite')

kit.begin('PlantPot',[collision((0,.19,0),(.33,.38,.33))])
for index,(y,radius) in enumerate([(0,.112),(.026,.12),(.355,.165),(.38,.169)]):
    if index==0: vertices=[]
    vertices.extend((radius*math.cos(i*math.tau/16),y,radius*math.sin(i*math.tau/16)) for i in range(16))
faces=[tuple(reversed(range(16)))]
faces.extend((r*16+i,r*16+(i+1)%16,(r+1)*16+(i+1)%16,(r+1)*16+i) for r in range(3) for i in range(16))
faces.append(tuple(range(48,64)))
kit.mesh('Tapered planter',vertices,faces,'Clay')
for index in range(9):
    angle=index*2.39996
    tip=(.24*math.cos(angle),.64+.07*math.sin(index*1.3),.24*math.sin(angle))
    rod('Stalk',(0,.365,0),tip,.005,'Leaf',6)
    side=(.074*math.sin(angle),0,-.074*math.cos(angle))
    vertices=[(0,.45,0),(tip[0]*.64+side[0],tip[1]-.055,tip[2]*.64+side[2]),tip,
              (tip[0]*.64-side[0],tip[1]-.055,tip[2]*.64-side[2]),(tip[0]*.57,tip[1]-.092,tip[2]*.57)]
    kit.mesh('Folded leaf',vertices,[(0,1,4),(1,2,4),(2,3,4),(3,0,4)],'Leaf')

kit.begin('BookShelf',[collision((0,1.04,0),(1.28,2.08,.32))])
box('Closed back',(0,1.034,.152),(1.28,2.07,.023),'Laminate')
for x in (-.625,.625):
    box('Bookcase side',(x,1.035,0),(.036,2.07,.32),'Laminate')
for y in (.105,.461,.838,1.211,1.589,2.053):
    box('Shelf plank',(0,y,0),(1.25,.043,.32),'Laminate',.005)

for variant,color in [('BookRed','BookRed'),('BookBlue','Blue'),('BookGreen','BookGreen')]:
    kit.begin(variant)
    box('Bound pages',(0,.122,0),(.039,.233,.153),'Laminate',.003)
    for x in (-.023,.023):
        box('Hard cover',(x,.124,0),(.007,.248,.166),color,.002)
    box('Rounded spine',(0,.124,-.081),(.052,.248,.009),color,.004)

kit.begin('OfficeCabinet',[collision((0,.454,0),(.61,.908,.54))])
box('Cabinet body',(0,.453,0),(.61,.906,.54),'Laminate',.01)
for y in (.184,.45,.718):
    box('Drawer face',(0,y,-.279),(.58,.247,.024),'Laminate',.008)
    box('Recessed drawer pull',(0,y+.046,-.292),(.172,.027,.012),'Steel',.003)

kit.begin('StickyNote')
box('Paper square',(0,.001,0),(.084,.002,.084),'Paper',.0004)
kit.begin('AccessCard')
panel('PVC card',(0,.0014,0),.086,.054,.0028,'Blue',.004,True)
box('Card stripe',(0,.003,-.015),(.075,.0005,.011),'Laminate',0)
kit.begin('SignBlank')
box('Folded generic sign',(0,.067,0),(.39,.134,.018),'Graphite',.006)
kit.export('06')
