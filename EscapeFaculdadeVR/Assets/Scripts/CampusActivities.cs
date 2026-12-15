using TMPro;
using UnityEngine;
using UnityEngine.Events;

public sealed class CampusActivities : MonoBehaviour
{
    private readonly string[] titles = { "Java", "Redes", "Dados", "IA" };
    private readonly string[] covers = { "#803524", "#17455B", "#245748", "#533453" };
    private readonly GameObject[] placed = new GameObject[4];

    private KeypadController lab, library;
    private TMP_Text example, screen, order, help;
    private GameObject drive;
    private AudioSource negative;
    private Material paint;
    public bool HasDrive { get; private set; }
    public bool KeyboardRaised { get; private set; }
    public int BookCount { get; private set; }
    public int Errors { get; private set; }
    public int Repeated { get; private set; }
    public float LastChange { get; private set; }
    public string Status => help.text;

    private void Start()
    {
        lab = Replace("Keypad_Lab");
        library = Replace("Keypad_Biblioteca");
        negative = GameObject.Find("Denied").GetComponent<AudioSource>();
        screen = GameObject.Find("Lab_Monitor_8").GetComponent<TMP_Text>();
        example = screen;
        screen.textWrappingMode = TextWrappingModes.NoWrap;
        paint = new Material(GameObject.Find("Keypad_01").transform.Find("Button_1").GetComponent<Renderer>().sharedMaterial);
        paint.DisableKeyword("_EMISSION");
        GameObject.Find("Keypad_01").GetComponent<KeypadController>().onWrongCode.AddListener(Record);
        GameObject.Find("Keypad_Professor").GetComponent<KeypadController>().onWrongCode.AddListener(Record);
        FindAnyObjectByType<ExitTerminal>().onAccessDenied.AddListener(Record);
        GameManager.Instance.onCardCollected.AddListener(Progress);
        Set(screen,"SEM USB\n<size=68%>Olhe o teclado</size>",.64f);
        Set(GameObject.Find("Ordem_Lab").GetComponentInChildren<TMP_Text>(),"Onde está o pendrive?",1.2f);
        Set(GameObject.Find("Lab_Quadro_1").GetComponent<TMP_Text>(),"Levante o teclado.",1.18f);
        Set(GameObject.Find("Lab_PostIt_2").GetComponentInChildren<TMP_Text>(),"USB",.48f);
        var keyboard = GameObject.Find("Keyboard_LabPuzzle").GetComponent<VRActionTarget>();
        keyboard.onConfirmed.AddListener(Reveal);
        var unit = Box("Estação USB",new Vector3(-7.55f,.92f,10.76f),new Vector3(.342f,.308f,.34f),"#23303B");
        Box("Friso",unit.transform.position+new Vector3(0,.095f,-.173f),new Vector3(.30f,.007f,.009f),"#A1DBCD");
        var socket = Action("Entrada_USB",new Vector3(-7.55f,.942f,10.578f),new Vector3(.254f,.108f,.03f),"#16716C","USB",Connect);
        Box("Conector",socket.transform.position+new Vector3(0,-.079f,-.002f),new Vector3(.142f,.043f,.039f),"#060B11");
        Box("Contato",socket.transform.position+new Vector3(0,-.073f,-.019f),new Vector3(.122f,.012f,.011f),"#91C4C9");
        order=GameObject.Find("Ordem_Biblioteca").transform.Find("Text").GetComponent<TMP_Text>();
        Set(order,"1  Java      2  Redes\n3  Banco de Dados      4  IA",.515f);
        Set(order.transform.parent.Find("Secao").GetComponent<TMP_Text>(),"ORDEM DE LEITURA",.47f);
        Box("Suporte",new Vector3(7.2f,.851f,15.46f),new Vector3(.69f,.038f,.38f),"#152536");
        Box("Mostrador",new Vector3(7.2f,1.332f,15.593f),new Vector3(.71f,.171f,.053f),"#13202C");
        help = Label(new Vector3(7.2f,1.332f,15.561f),.668f,.15f,"Olhe para os livros");
        Action("Desfazer_Livro",new Vector3(7.2f,.923f,15.292f),new Vector3(.48f,.106f,.044f),"#3F4753","DESFAZER",Undo);
        Box("Extensão do balcão",new Vector3(5.705f,.803f,15.58f),new Vector3(1.08f,.058f,.654f),"#C59B6C");
        Box("Base",new Vector3(5.705f,.387f,15.58f),new Vector3(.97f,.774f,.51f),"#503D34");
        Box("Coluna",new Vector3(7.2f,1.075f,15.618f),new Vector3(.39f,.412f,.045f),"#172435");
        int[] arrangement = { 2,0,3,1 };
        for (int k=0;k<4;k++)
        {
            int i=arrangement[k];
            string title = i==2 ? "Banco de Dados" : titles[i];
            Set(GameObject.Find("LivroPistaEtiqueta_"+i).transform.Find("Text").GetComponent<TMP_Text>(),title.ToUpperInvariant(),.97f);
            var pos = new Vector3(5.31f+k*.264f,1.166f,15.396f);
            Action("Livro_"+titles[i],pos,new Vector3(.246f,.34f,.072f),covers[i],i==2?"Banco\nde Dados":title,()=>Choose(i));

            Box("Dorso",pos+new Vector3(-.108f,0,-.038f),new Vector3(.014f,.329f,.008f),"#C6A472");
            Box("Apoio",pos+new Vector3(0,-.251f,.035f),new Vector3(.253f,.162f,.18f),"#303B47");
            var slot = new Vector3(6.976f+i*.15f,1.004f,15.512f);
            placed[i]=Box("Volume "+i,slot,new Vector3(.139f,.267f,.122f),covers[i]);
            var tag=Label(slot-Vector3.forward*.064f,.138f,.222f,(i+1)+"\n"+titles[i]);
            tag.transform.SetParent(placed[i].transform,true);
            placed[i].SetActive(false);
        }
        Progress();
    }

    private KeypadController Replace(string id)
    {
        var pad=GameObject.Find(id).GetComponent<KeypadController>();
        pad.UseActivity();
        foreach (Transform child in pad.transform)
            if (!child.GetComponent<AudioSource>()) child.gameObject.SetActive(false);
        var stand=GameObject.Find(id+"_Pedestal");
        if (stand!=null) stand.SetActive(false);
        return pad;
    }

    private void OnDestroy()
    {
        if (paint!=null) Destroy(paint);
    }

    private GameObject Box(string name, Vector3 pos, Vector3 size, string color)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=name;
        go.transform.SetParent(transform,false);
        go.transform.position=pos;
        go.transform.localScale=size;
        go.GetComponent<Collider>().enabled=false;
        var r=go.GetComponent<Renderer>();
        r.sharedMaterial=paint;
        ColorUtility.TryParseHtmlString(color,out var c);
        var props=new MaterialPropertyBlock();
        props.SetColor("_BaseColor",c);
        r.SetPropertyBlock(props);
        return go;
    }

    private static void Set(TMP_Text t,string value,float size)
    {
        t.enableAutoSizing=false;
        t.fontSize=size;
        t.text=value;
    }

    private TMP_Text Label(Vector3 pos,float width,float height,string title)
    {
        var t=Instantiate(example,transform);
        t.name="Legenda_"+title;
        t.transform.SetPositionAndRotation(pos,Quaternion.identity);
        t.transform.localScale=Vector3.one;
        t.rectTransform.sizeDelta=new Vector2(width,height);
        t.color=Color.white;
        t.textWrappingMode=TextWrappingModes.Normal;
        t.alignment=TextAlignmentOptions.Center;
        t.enableAutoSizing=true;
        t.fontSizeMin=.22f;
        t.fontSizeMax=.585f;
        t.text=title;
        return t;
    }

    private GameObject Action(string id,Vector3 p,Vector3 size,string color,string text,UnityAction callback)
    {
        var go=Box(id,p,size,color);
        go.layer=8;
        go.GetComponent<Collider>().enabled=true;
        var target=go.AddComponent<VRActionTarget>();
        target.onConfirmed.AddListener(callback);
        var label=Label(p-Vector3.forward*(size.z/2+.005f),size.x*.9f,size.y*.86f,text);
        label.transform.SetParent(go.transform,true);
        return go;
    }

    private void Reveal()
    {
        if (KeyboardRaised)
        {
            GameObject.Find("Lab_Debaixo_7").SetActive(false);
            return;
        }
        KeyboardRaised=true;
        GameObject.Find("Lab_Debaixo_7").SetActive(false);
        drive=Action("Pendrive_LAB",new Vector3(-6.77f,.796f,10.556f),new Vector3(.202f,.06f,.109f),"#19716A","USB",Pick);
        var plug=Box("Plugue",drive.transform.position+Vector3.right*.126f,new Vector3(.061f,.036f,.08f),"#B3C4D3");
        plug.transform.SetParent(drive.transform,true);
        drive.GetComponent<BoxCollider>().size=new Vector3(1.2f,1.72f,1.27f);
        Set(screen,"Pegue o USB",.59f);
        Progress();
    }

    private void Pick()
    {
        if (HasDrive) return;
        HasDrive=true;
        drive.GetComponent<Collider>().enabled=false;
        foreach (var r in drive.GetComponentsInChildren<Renderer>()) r.enabled=false;
        lab.onDigitAccepted.Invoke();
        Set(screen,"Conecte o USB\nà esquerda",.57f);
        Progress();
    }

    private void Connect()
    {
        if (lab.IsSolved) return;
        if (!HasDrive)
        {
            Set(screen,KeyboardRaised?"Falta pegar\no pendrive":"Procure sob\no teclado",.6f);
            Reject();
            return;
        }
        lab.ResolveActivity();
        Set(screen,"Gaveta aberta\nPegue LAB",.54f);
        Progress();
    }

    private void Choose(int index)
    {
        if (library.IsSolved) return;
        if (!GameManager.Instance.HasCard("LAB"))
        {
            help.text="Falta o cartão LAB";
            library.onPrerequisiteMissing.Invoke();
            return;
        }
        if (index!=BookCount)
        {
            help.text="<color=#FFB268>X   Posição "+(BookCount+1)+"</color>\nConfira a ordem";
            Reject();
            return;
        }
        placed[BookCount++].SetActive(true);
        library.onDigitAccepted.Invoke();
        if (BookCount==4) library.ResolveActivity();
        help.text=BookCount==4?"Pegue o cartão BIB":"OK   "+BookCount+" / 4";
        Progress();
    }

    private void Undo()
    {
        if (BookCount==0 || library.IsSolved) return;
        placed[--BookCount].SetActive(false);
        library.onDigitErased.Invoke();
        help.text="Posição "+(BookCount+1);
        Progress();
    }

    private void Progress()
    {
        LastChange=Time.time;
        Repeated=0;
    }

    private void Reject()
    {
        negative.Play();
        Record();
    }

    private void Record()
    {
        Errors++;
        Repeated++;
    }

    public string Hint(bool more)
    {
        var state=GameManager.Instance;
        if (!GameObject.Find("Door_01").GetComponentInChildren<DoorController>().IsOpen)
            return more ? "Digite o código do teclado e confirme em OK." : "Leia a pergunta no quadro ao lado da porta.";
        if (!state.HasCard("LAB"))
        {
            if (lab.IsSolved) return "Olhe para o cartão na gaveta do laboratório.";
            if (HasDrive) return "Conecte o pendrive à esquerda do monitor.";
            if (KeyboardRaised) return "Pegue o pendrive sob o teclado.";
            return more ? "Erga o teclado e pegue o pendrive." : "Confira a bancada do laboratório.";
        }
        if (!state.HasCard("BIB"))
            return library.IsSolved ? "Pegue o cartão no balcão." : more ? "Olhe para os livros na ordem da ficha." : "A ficha no balcão indica a ordem de leitura.";
        if (!state.HasCard("PROF"))
            return more ? "Junte o dia e o número do caderno. Depois abra a gaveta indicada." : "Veja o calendário na sala do professor.";
        return more ? "Apresente os cartões e olhe para a saída." : "Há um leitor ao lado da porta do hall.";
    }
}
