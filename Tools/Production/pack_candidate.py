"""Snapshot da campanha desde HEAD. Requer Python 3.10+ e Git. Não abre nem altera o Unity."""
from __future__ import annotations
import argparse, subprocess, hashlib, datetime, json, re, os, tempfile, zipfile, wave, io
from pathlib import Path, PurePosixPath
from collections import defaultdict

PRJ = "EscapeFaculdadeVR/"
A = PRJ + "Assets/"
C = A + "_EscapeFaculdade/"
SET = PRJ + "ProjectSettings/"
DOC = PRJ + "Docs/"
PKG = PRJ + "Packages/"
SCENE = C + "Scenes/Game.unity"
TOOLS = "Tools/Production/"
VOICE = C + "Audio/Campus/Professor"
OFL = A + "TextMesh Pro/Fonts/LiberationSans - OFL.txt"
LIC = DOC + "Production/Licenses/Cardboard_LICENSE.md"
ANDROID = C + "Editor/CardboardAndroidSetup.cs"
TMP = Path(os.environ.get("TEMP", tempfile.gettempdir())).resolve() / "efvrpack"
REPO = Path(subprocess.check_output(["git","rev-parse","--show-toplevel"],text=True).strip()).resolve()

def require(ok, note):
    if not ok:
        raise RuntimeError(note)

def git(*args, **kw):
    return subprocess.check_output(["git", *args], cwd=REPO, **kw)

def sha(data):
    return hashlib.sha256(data).hexdigest()

def safe(path):
    parts = path.split("/")
    require(path and all(x not in ("", ".", "..") and not x.endswith((" ", ".")) for x in parts)
        and not set(path) & set('\\:*?"<>|') and not any(ord(c)<32 for c in path), f"Caminho inválido {path!r}")
    require(not set(x.casefold() for x in parts) & {
        "logs","temp","library","builds","memorycaptures","recordings","obj","usersettings",
        "cache","caches","__pycache__",".git",".vs",".vscode",".idea",".gradle","node_modules","arteprofessor"
    }, "Diretório indevido " + path)
    require(not re.search(r"(?i)(?:\.(?:jks|keystore|pfx|cer|key|pem|p12|der|apk|aab|log|mp3|mp4|mkv|avi|webm|mov|docx?|pptx?|pdf|zip|rar|7z|env|wlt|csproj|slnx?|suo|local|user|tmp|bak|blend1|pyc|unitypackage)|(?:^|/)(?:google-services\.json|local\.properties|\.npmrc|\.git-credentials))(?:\.meta)?$",path), "Extensão indevida " + path)
    require(not re.search(r"(?i)(?:whatsapp|codex-clipboard|_reference_|audios - gustavo|rosto_fotos|/professor/|/professorprovisorio\.|retratoprofessor\.|/inter-regular)",path), "Arquivo de referência excluído " + path)
    if re.search(r"(?i)\.(ttf|otf|woff2?)(?:\.meta)?$",path):
        require(path.removesuffix(".meta") == A + "TextMesh Pro/Fonts/LiberationSans.ttf","Fonte sem licença verificada " + path)

def snapshot(commit):
    index = {}
    for entry in git("ls-tree","-r","-z",commit).split(b"\x00"):
        if not entry: continue
        header, raw = entry.split(b"\t",1)
        mode, kind, obj = header.decode("ascii").split()
        path = raw.decode("utf-8")
        if not path.startswith((A, SET, PKG, DOC, TOOLS,"SourceArt/Environment/")) and path not in ("README.md", PRJ+"README_ENTREGA.md", PRJ+"CREDITOS.md", PRJ+"CHANGELOG.md", PRJ+"NOTAS_DA_VERSAO.md"):
            continue
        require(kind=="blob" and mode in ("100644","100755"),"Submódulo ou link " + path)
        index[path]=obj
    files={}
    with subprocess.Popen(["git","cat-file","--batch"], cwd=REPO, stdout=subprocess.PIPE, stdin=subprocess.PIPE) as proc:
        for path, obj in index.items():
            proc.stdin.write((obj+"\n").encode())
            proc.stdin.flush()
            oid, typ, n=proc.stdout.readline().split()
            require(oid.decode()==obj and typ==b"blob","Blob inválido " + path)
            data=proc.stdout.read(int(n))
            require(proc.stdout.read(1)==b"\n" and len(data)==int(n),"Blob incompleto " + path)
            files[path]=data
        proc.stdin.close()
        require(proc.wait()==0, "Falha do git cat-file")
    return files

def select(path,version):
    if path.startswith(A):
        if path.startswith((A+"CompositionLayers/",A+"CompositionLayers.meta", C+"Art/Professor/", C+"Art/Professor.meta", C+"Prefabs/ProfessorProvisorio.", C+"Art/UI/RetratoProfessor.",C+"Editor/ProfessorLowPolySetup.",C+"Editor/CampusProfessorSetup.")):
            return False
        if path.startswith((A+"Scenes/",A+"Scenes.meta")) or ".scenetemplate" in path:
            return False
        if path.startswith((A+"Samples/XR ",A+"VRTemplateAssets/")):
            return path.removesuffix(".meta").endswith((".cs",".asmdef",".asmref",".inputactions",".shader",".shadergraph",".hlsl",".cginc"))
        return True
    if path.startswith(DOC):
        d=path.removeprefix(DOC)
        if d.startswith("Production/Evidence/"):
            return (d.startswith("Production/Evidence/entrega-"+version+"-") and d.endswith(".json")) or re.fullmatch(r"Production/Evidence/14_(laboratorio|biblioteca|refeitorio|exit_open)\.png",d)
        if d.startswith("qa/evidence/"):
            return bool(re.fullmatch(r"qa/evidence/VR[\w.\-]+\.(?:xml|json|csv|png|md)",d))
        return d.endswith(".md") and d != "PROFESSOR_LOW_POLY.md"
    if path.startswith(TOOLS):
        return path.endswith(".py") and "professor" not in path.lower()
    if path.startswith("SourceArt/"):
        return path.endswith(".blend") and not re.search("(?i)(professor|rosto|personagem|portrait)",path)
    return True

def resolve(files,version):
    # Mantém as dependências serializadas do protótipo de QA sem levar os vídeos, fontes e cenas de exemplo.
    guids={}
    for name,data in files.items():
        if name.startswith(A) and name.endswith(".meta"):
            key=re.search(rb"(?m)^guid: ([0-9a-fA-F]{32})",data)
            if key:
                require(key[1] not in guids,"GUID repetido " + name)
                guids[key[1]]=name
    out={}
    queue=[p for p in files if select(p,version)]
    while queue:
        path=queue.pop()
        if path in out: continue
        require(path in files, "Arquivo ou .meta sem commit " + path)
        safe(path)
        data=files[path]
        require(not data.startswith(b"version https://git-lfs.github.com/spec/v1"), "Ponteiro Git LFS " + path)
        if path.startswith(A):
            if path.endswith(".meta"):
                if path[:-5] in files: queue.append(path[:-5])
                else: require(b"folderAsset: yes" in data, "Arquivo ausente para " + path)
            elif not PurePosixPath(path).name.startswith("."):
                queue.append(path+".meta")
            for p in PurePosixPath(path).parents:
                if p.as_posix().startswith(A):
                    queue.append(p.as_posix()+".meta")
        if path.startswith((A,SET)) and not path.lower().endswith(('.png','.jpg','.exr','.tif','.ttf','.wav','.obj','.fbx')):
            for g in re.findall(rb'(?i)guid(?:\\?")?:\s*(?:\\?")?([0-9a-f]{32})',data):
                if g in guids and guids[g] not in out: queue.append(guids[g])
        if path.startswith(DOC) and path.endswith((".md",".xml",".json",".csv")):
            data=re.sub(rb"(?i)[a-z]:[\\/]+Users[\\/]+[^\\/\r\n\x60]+", b"~",data)
        if not path.endswith((".png",".jpg",".exr",".tif",".ttf",".wav",".obj",".fbx",".blend")):
            require(not re.search(rb"-----BEGIN [A-Z ]*PRIVATE KEY-----|(?i:android(?:keystore|keyalias)pass:\s*\S+|[A-Z]:[\\/]+Users[\\/]+)",data),"Inspecionar dado privado " + path)
        out[path]=data
    # Uma pasta 'folderAsset' pode não ter conteúdo, o ZIP precisa mantê-la.
    folders=set()
    for name,data in out.items():
        if name.endswith(".meta") and b"folderAsset: yes" in data and not any(p.startswith(name[:-5]+"/") for p in out):
            folders.add(name[:-5]+"/")
    for folder in folders: safe(folder.rstrip("/"))
    return out,folders

def validate(d,version):
    for name in [SCENE,SCENE+".meta",C+"Scenes/Escape_Cardboard_Prototype.unity",ANDROID,
            A+"Tests/PlayMode/CampaignPlayModeTests.cs",A+"Scripts/VRGazeInteractor.cs",
            C+"Art/UI/ProfessorAbertura.png", SET+"ProjectVersion.txt",SET+"ProjectSettings.asset",
            SET+"EditorBuildSettings.asset",PKG+"manifest.json", PKG+"packages-lock.json",
            "README.md",PRJ+"CREDITOS.md",PRJ+"CHANGELOG.md", PRJ+"README_ENTREGA.md",
            LIC,OFL,DOC+"Production/ASSET_LICENSES.md",DOC+"qa/TEST_RESULTS.md"]:
        require(name in d and d[name],"Falta arquivo " + name)
    for name in d: safe(name)
    require(len(set(x.casefold() for x in d))==len(d), "Caminhos duplicados")
    for name in d:
        if name.startswith(A) and not name.endswith(".meta"):
            require(name+".meta" in d,"Meta ausente " + name)
    scenes=re.findall(rb"(?m)^  - enabled: 1\r?\n    path: (.+?)\r?\n    guid: (\w+)",d[SET+"EditorBuildSettings.asset"])
    require(len(scenes)==1 and scenes[0][0].decode()==SCENE.removeprefix(PRJ) and b"guid: "+scenes[0][1] in d[SCENE+".meta"],"Cena da campanha")
    require(b"m_EditorVersion: 6000.6.7f1" in d[SET+"ProjectVersion.txt"],"Versão do Editor")
    cfg=d[SET+"ProjectSettings.asset"].decode("utf-8-sig")
    for field,value in [("bundleVersion",version),("AndroidTargetArchitectures","3"),("AndroidMinSdkVersion","26"),("AndroidTargetSdkVersion","36"),("Android","com.escapefaculdadevr.prototype"),("AndroidKeystoreName",""),("AndroidKeyaliasName","")]:
        require(re.search(r"(?m)^ +"+field+r":[ \t]*"+re.escape(value)+r"[ \t]*\r?$",cfg), "Conferir ProjectSettings/"+field)
    code=int(re.search(r"(?m)^  AndroidBundleVersionCode: (\d+)", cfg)[1])
    require(code>11, "versionCode 11 já utilizado em beta.10")
    require(b"BuildCampaignDelivery()" in d[ANDROID],"Método de entrega")
    man=json.loads(d[PKG+"manifest.json"])["dependencies"]
    lock=json.loads(d[PKG+"packages-lock.json"])["dependencies"]
    require(not (set(man)-set(lock)) and all(not str(v).startswith("file:") for v in man.values())
        and all(v["source"] not in ("local","embedded") and not v["version"].startswith("file:") for v in lock.values()), "Dependência UPM não fixada ou local")
    card=lock["com.google.xr.cardboard"]
    require(card["hash"]=="7fb2c0e438d2ef686f51cd59b53da16cc07b1b68" and card["version"]==man["com.google.xr.cardboard"], "SDK Cardboard")
    voices=[p for p in d if p.startswith(VOICE) and p.endswith(".wav")]
    require(len(voices)==12,"Quantidade de vozes alterada")
    for v in voices:
        with wave.open(io.BytesIO(d[v]),"rb") as w:
            require(w.getnchannels()==1 and w.getnframes()>100,"WAV inválido " + v)
    require(b"SIL OPEN FONT LICENSE" in d[OFL].upper() and b"Apache License" in d[LIC],"Licenças")
    for author in [b"Gustavo Henrique da Silva Barbosa Pereira", b"Louize Vinciaqui Garcia"]:
        require(author in d[PRJ+"CREDITOS.md"], "Créditos")
    return code

def pack(args):
    TMP.mkdir(exist_ok=True,parents=True)
    commit=git("rev-parse","--verify","HEAD^{commit}").decode().strip()
    files=snapshot(commit)
    version=re.search(rb"(?m)^  bundleVersion: (\S+)",files[SET+"ProjectSettings.asset"])[1].decode()
    require(version==args.version,"A versão em HEAD é "+version+", esperava "+args.version)
    d,folders=resolve(files, version)
    code=validate(d,version)
    print(json.dumps({"commit":commit,"version":version,"versionCode":code,"tracked_files":len(d),"bytes":sum(map(len,d.values())),"empty_dirs":len(folders)},ensure_ascii=False),flush=True)
    if args.audit:
        print("Inventário conferido. ZIP não solicitado.")
        return
    out=args.out.expanduser().resolve()
    require(out.suffix.lower()==".zip" and not out.is_relative_to(REPO) and out.parent.is_dir(),"Use ZIP fora do repositório em pasta existente.")
    verify=out.with_suffix(".verificacao.json")
    require(not out.exists() and not verify.exists(),"Já existe uma entrega com esse nome.")
    # Carimbo fixo do commit, sem timestamps de execução, paths locais ou metadados das máquinas.
    dt=datetime.datetime.fromtimestamp(int(git("show","-s","--format=%ct",commit)),datetime.timezone.utc)
    d["LEIA_PRIMEIRO.txt"]=f"""EscapeFaculdadeVR {version} • versionCode {code}
Revisão local {commit}

Esta é uma candidata para avaliação local. A aprovação em celular e visor Cardboard continua pendente.
Extraia o ZIP para um caminho curto. Abra a subpasta EscapeFaculdadeVR no Unity Hub com Unity 6000.6.7f1 e Android Build Support, SDK, NDK e OpenJDK do Editor.
O primeiro carregamento requer Git e internet. O Unity baixa as dependências travadas em Packages/packages-lock.json, inclusive Cardboard v1.36.0. Não é um pacote offline.
Abra Assets/_EscapeFaculdade/Scenes/Game.unity e use Play. Para o teste no Editor, mire com as setas ou com o botão direito do mouse.
No terminal da raiz extraída, com o Editor fechado, use PowerShell para gerar localmente o APK de avaliação com a assinatura de desenvolvimento da sua máquina.

& 'C:\\Program Files\\Unity\\Hub\\Editor\\6000.6.7f1\\Editor\\Unity.exe' -batchmode -projectPath "$PWD\\EscapeFaculdadeVR" -buildTarget Android -executeMethod EscapeFaculdade.EditorTools.CardboardAndroidSetup.BuildCampaignDelivery -quit -logFile "$PWD\\build.log"

O APK fica em EscapeFaculdadeVR/Builds/Android/. Nenhuma chave acompanha o projeto. Assinaturas de computadores diferentes podem impedir a atualização direta.
O projeto inclui as falas tratadas e o retrato usado na campanha exclusivamente para uso no jogo. Não redistribua materiais privados nem publique este pacote.
Mídia original, arquivos de estudo do personagem 3D, tutoriais, exemplos não utilizados, fontes dispensáveis e caches ficaram fora da entrega. As fontes Blender e as ferramentas de autoria são opcionais. O Editor importa as malhas e os sons prontos de Assets.
Alguns links históricos no material de QA apontam para arquivos arquivados no repositório. Consulte EscapeFaculdadeVR/CREDITOS.md e EscapeFaculdadeVR/Docs/Production/ASSET_LICENSES.md.
O arquivo SHA256.txt lista os hashes dos itens extraídos, exceto ele próprio.
""".encode("utf-8")
    d["SHA256.txt"]="".join(f"{sha(v)}  {k}\n" for k,v in sorted(d.items())).encode("utf-8")
    with zipfile.ZipFile(out,"x",compression=zipfile.ZIP_DEFLATED,compresslevel=5) as z:
        for name in sorted(set(d)|folders):
            safe(name.rstrip('/'))
            info=zipfile.ZipInfo(name,dt.timetuple()[:6])
            info.create_system=3
            info.external_attr=((0o40755<<16)|0x10) if name.endswith("/") else 0o100644<<16
            z.writestr(info,d.get(name,b""),compress_type=zipfile.ZIP_DEFLATED,compresslevel=5)
    with tempfile.TemporaryDirectory(prefix="v",dir=TMP) as tmp:
        root=Path(tmp).resolve()
        with zipfile.ZipFile(out,"r") as z:
            require(z.testzip() is None,"CRC")
            require(len(z.namelist())==len(d)+len(folders) and set(z.namelist())==set(d)|folders, "Conteúdo inesperado")
            for item in z.infolist():
                safe(item.filename.rstrip('/'))
                require((root/item.filename).resolve().is_relative_to(root), "Caminho fora da extração")
            z.extractall(root)
        actual={p.relative_to(root).as_posix():p.read_bytes() for p in root.rglob("*") if p.is_file()}
        require(actual==d and all((root/x).is_dir() for x in folders), "Conteúdo extraído divergente")
        validate(actual,version)
        for line in actual["SHA256.txt"].decode().splitlines():
            digest,name=line.split("  ",1)
            require(sha(actual[name])==digest,"SHA-256 incorreto em "+name)
    result={"commit":commit,"version":version,"versionCode":code,"filename":out.name,"zip_bytes":out.stat().st_size,
        "zip_sha256":sha(out.read_bytes()),"files":len(d),"empty_dirs":len(folders),"crc":True,"fresh_extraction":True,
        "all_file_hashes":True,"unity_meta_and_dependencies":True,"campaign_scene":SCENE,"cardboard":"1.36.0",
        "unity_import_from_zip":"PENDENTE","device":"PENDENTE","scope":"ZIP do projeto, APK separado. Sem publicação."}
    with verify.open("x",encoding="utf-8") as f:
        json.dump(result,f,ensure_ascii=False,indent=2)
    print(json.dumps(result,ensure_ascii=False),flush=True)

if __name__=="__main__":
    ap=argparse.ArgumentParser()
    ap.add_argument("--version",default="1.0.0-rc.1")
    ap.add_argument("--out",type=Path,default=Path.home()/"Downloads/EscapeFaculdadeVR-1.0.0-rc.1-projeto.zip")
    ap.add_argument("--audit",action="store_true",help="Validar o inventário, sem montar o ZIP.")
    pack(ap.parse_args())

