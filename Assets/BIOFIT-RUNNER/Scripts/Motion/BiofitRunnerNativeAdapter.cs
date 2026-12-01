using System;
using System.Reflection;
using UnityEngine;

namespace Biofit.Runner.Motion
{
    // Vendor scripts are local and may be compiled in another asmdef.
    // Native hook has explicit Preserve and is invoked on the Unity main thread.
    internal sealed class BiofitRunnerNativeAdapter
    {
        private Type type;
        private MethodInfo getBody,getEpoch,getActive,getExists,getAdvancing,setBody,setSession,submit;
        private bool fault;
        private Type practiceType;
        private MethodInfo practiceAllowed,practiceGet,practicePlaying,practiceQuit,practiceSnapshot,menuRequest,startSelected;
        public int TakeMenuRequest()=>PracticeAvailable?Read(menuRequest,0):0;
        public string StartSelected(bool training,bool automatic)=>PracticeAvailable?Read(startSelected,"HOOK NO DISPONIBLE",training,automatic):"HOOK NO DISPONIBLE";
        public bool PracticeAvailable=>practiceType!=null&&!fault;
        public bool Practice=>PracticeAvailable&&Read(practiceGet,false);
        public bool PracticePlaying=>PracticeAvailable&&Read(practicePlaying,false);
        public string Snapshot()=>PracticeAvailable?Read(practiceSnapshot,"NO_NATIVE_SNAPSHOT"):"NO_R07_HOOK";
        public bool QuitPractice()=>PracticeAvailable&&Read(practiceQuit,false);
        public void AllowPractice(bool allowed)
        {
            if(!PracticeAvailable)return;
            try{practiceAllowed.Invoke(null,new object[]{allowed});}catch(Exception e){Fail(e);}
        }
        public bool Available=>type!=null&&!fault;
        public string Error {get;private set;}
        public BiofitRunnerNativeAdapter()
        {
            try
            {
                foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    var found=assembly.GetType("BiofitRunnerNativeMotion",false);
                    if(found==null)continue;
                    if(type!=null)throw new InvalidOperationException("Hook nativo duplicado");
                    type=found;
                }
                if(type==null)throw new InvalidOperationException("Falta aplicar migracion R0.4 local");
                getBody=Find("GetBodyMode",typeof(bool));
                getEpoch=Find("GetEpoch",typeof(int));
                getActive=Find("GetRunActive",typeof(bool));
                getExists=Find("GetRunExists",typeof(bool));
                getAdvancing=Find("GetAdvancing",typeof(bool));
                setBody=Find("TrySetBodyMode",typeof(bool),typeof(bool));
                setSession=Find("SetSession",typeof(void),typeof(bool));
                submit=Find("Submit",typeof(bool),typeof(string),typeof(int));
                foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    var found=assembly.GetType("BiofitRunnerPracticeNative",false);
                    if(found==null)continue;
                    if(practiceType!=null)throw new InvalidOperationException("Hook R0.7 duplicado");
                    practiceType=found;
                }
                if(practiceType==null)throw new InvalidOperationException("Falta aplicar tools/Aplicar-PracticeR07.ps1");
                practiceAllowed=PracticeMethod("SetAllowed",typeof(void),typeof(bool));
                practiceGet=PracticeMethod("GetPractice",typeof(bool));practicePlaying=PracticeMethod("GetPlaying",typeof(bool));
                practiceQuit=PracticeMethod("QuitPractice",typeof(bool));practiceSnapshot=PracticeMethod("Snapshot",typeof(string));
                menuRequest=PracticeMethod("TakeMenuRequest",typeof(int));
                startSelected=PracticeMethod("StartSelected",typeof(string),typeof(bool),typeof(bool));
                SetSession(false);
                SetBody(PlayerPrefs.GetInt("BiofitRunner.BodyMode",1)!=0);
            }
            catch(Exception e){Fail(e);}
        }
        private MethodInfo PracticeMethod(string name,Type result,params Type[] args)
        {
            var m=practiceType.GetMethod(name,BindingFlags.Public|BindingFlags.Static,null,args,null);
            if(m==null||m.ReturnType!=result)throw new MissingMethodException(practiceType.FullName,name);
            return m;
        }
        private MethodInfo Find(string name,Type result,params Type[] args)
        {
            var m=type.GetMethod(name,BindingFlags.Public|BindingFlags.Static,null,args,null);
            if(m==null||m.ReturnType!=result)throw new MissingMethodException(type.FullName,name);
            return m;
        }
        private void Fail(Exception e)
        {
            if(fault)return;
            fault=true;Error=e.GetBaseException().Message;
            try{setSession?.Invoke(null,new object[]{false});}catch(Exception){}
            Debug.LogError("[BIOFIT RUNNER R0.4] "+Error);
        }
        private T Read<T>(MethodInfo m,T fallback,params object[] args)
        {
            if(!Available)return fallback;
            try{return (T)m.Invoke(null,args);}
            catch(Exception e){Fail(e);return fallback;}
        }
        public bool Body=>Read(getBody,true);
        public int Epoch=>Read(getEpoch,-1);
        public bool Active=>Read(getActive,false);
        public bool RunExists=>Read(getExists,true);
        public bool Advancing=>Read(getAdvancing,false);
        public bool SetBody(bool body)
        {
            bool ok=Read(setBody,false,body);
            if(ok){PlayerPrefs.SetInt("BiofitRunner.BodyMode",body?1:0);PlayerPrefs.Save();}
            return ok;
        }
        public void SetSession(bool ready)
        {
            if(!Available)return;
            try{setSession.Invoke(null,new object[]{ready});}
            catch(Exception e){Fail(e);}
        }
        public bool Dispatch(string command,int epoch)=>Read(submit,false,command,epoch);
    }
}
