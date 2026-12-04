"""Read-only baseline inventory. Run with Python 3; no third-party dependencies."""
from pathlib import Path
import hashlib
import json
import re
import subprocess

ROOT = Path(__file__).resolve().parents[2]
PROJECT = ROOT / 'EscapeFaculdadeVR'
OUTPUT = PROJECT / 'Docs' / 'Production' / 'Evidence'


def main():
    OUTPUT.mkdir(parents=True, exist_ok=True)
    tracked = subprocess.check_output(['git', 'ls-files', '-z'], cwd=ROOT).decode().split('\0')
    files = [ROOT / name for name in tracked if name and (ROOT / name).is_file()]
    hashes = {p.relative_to(ROOT).as_posix(): hashlib.sha256(p.read_bytes()).hexdigest()
              for p in files if '/Assets/' in p.as_posix() or '/Packages/' in p.as_posix()
              or '/ProjectSettings/' in p.as_posix()}
    guid_paths = {}
    for p in files:
        if p.suffix == '.meta':
            match = re.search(r'^guid: ([a-f0-9]{32})$', p.read_text(errors='replace'), re.M)
            if match:
                guid_paths.setdefault(match[1], []).append(p.relative_to(ROOT).as_posix())
    scenes = []
    for p in files:
        if p.suffix == '.unity':
            text = p.read_text(errors='replace')
            scenes.append({'path': p.relative_to(PROJECT).as_posix(),
                           'serializedGameObjects': len(re.findall(r'^--- !u!1 &', text, re.M)),
                           'scriptGuids': sorted(set(re.findall(r'm_Script: \{fileID: \d+, guid: ([a-f0-9]{32})', text))),
                           'methods': sorted(set(re.findall(r'm_MethodName: (.+)', text)))})
    own_scripts = [p.relative_to(PROJECT).as_posix() for p in files if p.suffix == '.cs'
                   and any(part in p.as_posix() for part in ['/Assets/Scripts/', '/Assets/_EscapeFaculdade/'])]
    report = {'commit': subprocess.check_output(['git', 'rev-parse', 'HEAD'], cwd=ROOT).decode().strip(),
              'trackedFiles': len(files), 'scenes': scenes, 'ownScripts': sorted(own_scripts),
              'packages': json.loads((PROJECT/'Packages/manifest.json').read_text())['dependencies'],
              'duplicateMetaGuids': {k:v for k,v in guid_paths.items() if len(v)>1},
              'scope': 'Static inventory only. Serialized counts exclude inherited prefab objects. No runtime validation.'}
    (OUTPUT/'01_repository_inventory.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    (OUTPUT/'01_source_hashes.json').write_text(json.dumps(hashes,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'trackedFiles':len(files), 'scenes':len(scenes), 'ownScripts':len(own_scripts),
                      'duplicateMetaGuids':len(report['duplicateMetaGuids'])}))


if __name__ == '__main__':
    main()
