$ErrorActionPreference='Stop'
$root=Join-Path ([IO.Path]::GetTempPath()) ('biofit-r04-fixture-'+[guid]::NewGuid().ToString('N'))
$script=Join-Path (Split-Path $PSScriptRoot -Parent) 'tools\Aplicar-ControlCorporalR04.ps1'
$enc=New-Object System.Text.UTF8Encoding($false)
function Assert($ok,[string]$message){if(!$ok){throw $message}}
$trackSource=@'
using System.Collections;
using UnityEngine;
public class TrackManager : MonoBehaviour
{
    public CharacterInputController characterController;
    public bool isLoaded, m_IsMoving, m_IsTutorial;
    public float minSpeed, maxSpeed, m_Speed, timeToStart, worldDistance;
    public IEnumerator Begin()
    {
        yield return null;
    }
    public void End() {}
    public void StartMove(bool isRestart = true)
    {
        characterController.StartMoving();
        m_IsMoving = true;
        if (isRestart)
            m_Speed = minSpeed;
    }
    public void StopMove() { m_IsMoving = false; }
    void Update()
    {
        if (!m_IsMoving)
            return;

        float scaledSpeed = m_Speed * Time.deltaTime;
        worldDistance += scaledSpeed;
        if (!m_IsTutorial)
        {
            if (m_Speed < maxSpeed) m_Speed += Time.deltaTime;
            else m_Speed = maxSpeed;
        }
    }
}
'@
$charSource=@'
using UnityEngine;
public class CharacterInputController : MonoBehaviour
{
    public TrackManager trackManager;
    protected bool m_IsRunning,m_Jumping,m_Sliding;
    protected int m_CurrentLane;
    protected float m_JumpStart,m_SlideStart;
    public int currentLife;
    static int s_MovingHash;
    protected Vector3 m_TargetPosition;
    protected bool TutorialMoveCheck(int x) { return true; }
    public void StartMoving() { m_IsRunning=true; }
    protected void Update ()
    {
#if UNITY_EDITOR
        if(TutorialMoveCheck(0)) ChangeLane(1);
        if(TutorialMoveCheck(1)) Jump();
#else
        if(TutorialMoveCheck(2)) Slide();
#endif

        Vector3 verticalTargetPosition = m_TargetPosition;
        float a = (trackManager.worldDistance - m_JumpStart) / 2;
        float b = (trackManager.worldDistance - m_SlideStart) / 2;
    }
    public void Jump()
    {
        m_JumpStart = trackManager.worldDistance;
    }
    public void Slide()
    {
        m_SlideStart = trackManager.worldDistance;
    }
    public void ChangeLane(int direction) {}
}
'@
function MakeFixture([string]$folder,[string]$trackText){
    $r=Join-Path $folder 'Assets\UnityTechnologies\Endless Runner\Runtime'
    New-Item -ItemType Directory -Path (Join-Path $r 'Tracks'),(Join-Path $r 'Characters') -Force|Out-Null
    [IO.File]::WriteAllText((Join-Path $r 'Tracks\TrackManager.cs'),$trackText,$enc)
    [IO.File]::WriteAllText((Join-Path $r 'Characters\CharacterInputController.cs'),$charSource,$enc)
    return $r
}
try{
    $good=Join-Path $root 'good'
    $r=MakeFixture $good $trackSource
    $t=Join-Path $r 'Tracks\TrackManager.cs';$c=Join-Path $r 'Characters\CharacterInputController.cs'
    & $script -ProjectRoot $good -Fixture
    $tt=[IO.File]::ReadAllText($t);$cc=[IO.File]::ReadAllText($c)
    Assert ($tt.IndexOf('GateTrack(this)') -lt $tt.IndexOf('float scaledSpeed')) 'Gate must precede integration'
    Assert ($tt.Contains('BeginRun(this)') -and $tt.Contains('StartRun(this)') -and $tt.Contains('StopRun(this)') -and $tt.Contains('EndRun(this)')) 'Lifecycle hooks missing'
    Assert ($cc.Contains('BiofitDispatchGesture') -and $cc.Contains('GestureDistance(trackManager, m_JumpStart)') -and $cc.Contains('GestureDistance(trackManager, m_SlideStart)')) 'Character hooks missing'
    & $script -ProjectRoot $good -Fixture
    Assert (([IO.File]::ReadAllText($t)) -ceq $tt) 'Idempotence failed'
    Assert (([IO.File]::ReadAllText($c)) -ceq $cc) 'Idempotence failed'
    [IO.File]::AppendAllText($c,'// changed')
    $failed=$false;try{& $script -ProjectRoot $good -Fixture}catch{$failed=$true}
    Assert $failed 'Modified installation not rejected'
    Assert (([IO.File]::ReadAllText($c)).EndsWith('// changed')) 'Local edit overwritten'
    $bad=Join-Path $root 'bad'
    $broken=$trackSource.Replace('float scaledSpeed = m_Speed * Time.deltaTime;','float scaledSpeed = 42;')
    $r=MakeFixture $bad $broken
    $t=Join-Path $r 'Tracks\TrackManager.cs';$c=Join-Path $r 'Characters\CharacterInputController.cs'
    $failed=$false;try{& $script -ProjectRoot $bad -Fixture}catch{$failed=$true}
    Assert $failed 'Incompatible anchor not rejected'
    Assert (([IO.File]::ReadAllText($t)) -ceq $broken) 'Track overwritten before validation'
    Assert (([IO.File]::ReadAllText($c)) -ceq $charSource) 'Character overwritten before validation'
    Assert (!(Test-Path (Join-Path $r 'Tracks\BiofitRunnerNativeMotion.cs'))) 'Native file created on rejected patch'
    Write-Host 'R0.4 migration synthetic tests OK'
}finally{if(Test-Path $root){Remove-Item -LiteralPath $root -Recurse -Force}}
