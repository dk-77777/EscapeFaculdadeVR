using TMPro;
using UnityEngine;
using UnityEngine.Events;

public sealed class CampusActivities : MonoBehaviour
{
    private readonly string[] titles = { "Java", "Redes", "Dados", "IA" };
    private readonly string[] covers = { "#BC4425", "#165AA2", "#008361", "#804397" };
    private readonly GameObject[] placed = new GameObject[4];

    private KeypadController lab, library, office;
    private TMP_Text monitor, file, drawerNumber;
    private bool drawerOpen;
    private GameObject undo;
    public string OfficeObjective => drawerOpen ? "Pegue o cartão PROF" :
        office != null && office.IsSolved ? "Abra a gaveta 03 à esquerda" : "Leia o quadro do professor";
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
        BuildOffice();
        FindAnyObjectByType<ExitTerminal>().onAccessDenied.AddListener(Record);
        GameManager.Instance.onCardCollected.AddListener(OnPickup);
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
        BuildReadingDesk();
        OnPickup();
    }

    private void BuildReadingDesk()
    {
        GameObject.Find("Ordem_Biblioteca").SetActive(false);
        Box("Extensão do balcão",new Vector3(5.705f,.803f,15.58f),new Vector3(1.08f,.058f,.654f),"#C59B6C");
        Box("Base",new Vector3(5.705f,.387f,15.58f),new Vector3(.97f,.774f,.51f),"#503D34");
        help = Label(new Vector3(6.3f,1.544f,15.484f),1.345f,.105f,"");
        order = Label(new Vector3(6.3f,1.422f,15.484f),1.345f,.101f,"");
        help.fontSizeMax=.76f;
        order.fontSizeMax=.82f;
        order.textWrappingMode=TextWrappingModes.NoWrap;
        undo=Action("Desfazer_Livro",new Vector3(7.236f,.921f,15.417f),
            new Vector3(.323f,.15f,.144f),"#75452C","Desfazer",Undo);
        undo.transform.rotation=Quaternion.Euler(10,25,0);
        // The page blocks, foil and bindings are batched in Campus.bytes.
        int[] arrangement = { 2,0,3,1 };
        for (int k=0;k<4;k++)
        {
            int i=arrangement[k];
            GameObject.Find("LivroPistaEtiqueta_"+i).SetActive(false);
            var pos = new Vector3(5.783f+k*.35f,1.09f,15.365f);
            string title = i==2 ? "Banco de\nDados" : titles[i];
            var book=Action("Livro_"+titles[i],pos,new Vector3(.274f,.42f,.021f),
                covers[i],"<b>"+title+"</b>",()=>Choose(i));
            var label=book.GetComponentInChildren<TMP_Text>();
            label.rectTransform.sizeDelta=new Vector2(.245f,.143f);
            label.transform.position=pos+new Vector3(0,-.057f,-.017f);
            label.textWrappingMode=TextWrappingModes.NoWrap;
            label.fontSizeMax=.685f;
            var hit=book.GetComponent<BoxCollider>();
            hit.center=new Vector3(-.028f,0,1.9f);
            hit.size=new Vector3(1.126f,1,5.2f);
            var tab=pos+new Vector3(.098f,.174f,-.022f);
            placed[i]=Box("Marcador "+titles[i],tab,new Vector3(.063f,.098f,.014f),"#FFE399");
            var tag=Label(tab-Vector3.forward*.009f,.06f,.087f,"<b>"+(i+1)+"</b>");
            tag.color=new Color(.07f,.13f,.17f);
            tag.transform.SetParent(placed[i].transform,true);
            placed[i].SetActive(false);
        }
    }

    private void UpdateReadingDesk(bool mistake=false)
    {
        bool complete=library.IsSolved;
        undo.SetActive(BookCount>0 && !complete);
        order.text="<b><color=#FFD790>1</color> Java    <color=#FFD790>2</color> Redes    <color=#FFD790>3</color> Banco de Dados    <color=#FFD790>4</color> IA</b>";
        if (complete)
        {
            help.text="<color=#91FFE1><b>Leitura concluída</b></color>";
            order.text=GameManager.Instance.HasCard("BIB") ? "Próxima sala: professor" : "Pegue o cartão BIB à direita";
        }
        else if (!GameManager.Instance.HasCard("LAB"))
            help.text="Falta o cartão LAB do laboratório";
        else if (mistake)
            help.text="<color=#FFBE81>Posição "+(BookCount+1)+"   ·   Tente "+BookName()+"</color>";
        else
            help.text=BookCount==0 ? "Olhe para as capas nesta ordem" :
                "<color=#91FFE1>"+BookCount+" de 4</color>    Agora olhe para "+BookName();
    }

    private string BookName() => BookCount==2 ? "Banco de Dados" : titles[BookCount];

    private void BuildOffice()
    {
        var room=GameObject.Find("SalaDoProfessor").transform;
        var note=room.Find("Nota_Senha");
        Set(note.Find("Titulo").GetComponent<TMP_Text>(),"<b>SENHA DE ACESSO</b>",.98f);
        Set(note.Find("Text").GetComponent<TMP_Text>(),
            "Dia <b>4</b>      Caderno <b>03</b>\n<size=78%>Primeiro o dia, depois o caderno.\nUse o zero. Confirme em <b>OK</b>.</size>",1.22f);
        file=room.Find("Plano_Anti_IA_FINAL_v7/Text").GetComponent<TMP_Text>();
        monitor=Label(file.transform.position,.488f,.26f,"");
        var handle=GameObject.Find("Abrir_Gaveta_03");
        drawerNumber=handle.transform.Find("NumeroGaveta").GetComponent<TMP_Text>();
        drawerNumber.transform.localScale=new Vector3(.36f,1f,1f);
        drawerNumber.rectTransform.sizeDelta=new Vector2(2.1f,.86f);
        drawerNumber.transform.localPosition=Vector3.back*.56f;
        drawerNumber.textWrappingMode=TextWrappingModes.NoWrap;
        Set(drawerNumber,"<b>03</b>",7.8f);
        handle.GetComponent<BoxCollider>().size=new Vector3(1.17f,1.96f,1.1f);
        handle.GetComponent<VRActionTarget>().onConfirmed.AddListener(OpenDrawer);
        office=GameObject.Find("Keypad_Professor").GetComponent<KeypadController>();
        office.onWrongCode.AddListener(OfficeError);
        office.onCorrectCode.AddListener(OfficeUnlocked);
        office.onDigitAccepted.AddListener(OfficePrompt);
        office.onDigitErased.AddListener(OfficePrompt);
    }

    private void OfficePrompt()
    {
        monitor.text=GameManager.Instance.HasCard("BIB") ?
            "<color=#A7F3DA><b>3 dígitos</b></color>\nLeia o quadro\nConfirme em OK" : "Pegue o cartão\n<b>BIB</b> na biblioteca";
    }

    private void OfficeError()
    {
        Record();
        monitor.text="<color=#FFBC82>Senha incorreta</color>\n<b>4</b> e depois <b>03</b>\nConfirme em OK";
    }

    private void OfficeUnlocked()
    {
        monitor.gameObject.SetActive(false);
        file.enableAutoSizing=true;
        file.fontSizeMin=.3f;
        file.fontSizeMax=.67f;
        file.text="<color=#97FFD8><b>Senha aceita</b></color>\nAbra a <b>gaveta 03</b>\nà esquerda";
        drawerNumber.color=new Color(.57f,1f,.82f);
        Progress();
    }

    private void OpenDrawer()
    {
        if (drawerOpen) return;
        drawerOpen=true;
        drawerNumber.color=Color.white;
        file.text="<b>Gaveta aberta</b>\nOlhe para o\ncartão PROF";
        Progress();
    }

    private void OnPickup()
    {
        UpdateReadingDesk();
        if (!office.IsSolved) OfficePrompt();
        if (GameManager.Instance.HasCard("PROF"))
            file.text="<b>Cartão coletado</b>\nVá para a saída";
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
        GameObject.Find("Lab_Debaixo_7")?.SetActive(false);
        if (KeyboardRaised) return;
        KeyboardRaised=true;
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
            UpdateReadingDesk();
            library.onPrerequisiteMissing.Invoke();
            return;
        }
        if (index!=BookCount)
        {
            UpdateReadingDesk(true);
            Reject();
            return;
        }
        placed[BookCount++].SetActive(true);
        library.onDigitAccepted.Invoke();
        if (BookCount==4) library.ResolveActivity();
        UpdateReadingDesk();
        Progress();
    }

    private void Undo()
    {
        if (BookCount==0 || library.IsSolved) return;
        placed[--BookCount].SetActive(false);
        library.onDigitErased.Invoke();
        UpdateReadingDesk();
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
            return library.IsSolved ? "Pegue o cartão BIB à direita dos livros." :
                more ? "Olhe para a capa de "+BookName()+"." : "Siga a ordem acima dos livros no balcão.";
        if (!state.HasCard("PROF"))
        {
            if (drawerOpen) return "Olhe para o cartão PROF na bandeja aberta.";
            if (office.IsSolved) return "Olhe para o puxador 03 à esquerda da mesa.";
            return more ? "Digite 403 no teclado e confirme em OK." : "Leia o quadro. Digite o dia e depois o caderno, com o zero.";
        }
        return more ? "Apresente os cartões e olhe para a saída." : "Há um leitor ao lado da porta do hall.";
    }
}
