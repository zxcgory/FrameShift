#include <stdio.h>
#include <initializer_list>
#include <windows.h>
#include <mmdeviceapi.h>
#include <audiopolicy.h>
#include <wrl/client.h>
using Microsoft::WRL::ComPtr;
#define OK(call) if(FAILED(call)) return -1
extern "C" __declspec(dllexport) int Sessions72(DWORD* ids,int cap,int flags){
 ComPtr<IMMDeviceEnumerator> e;
 OK(CoCreateInstance(__uuidof(MMDeviceEnumerator),nullptr,CLSCTX_ALL,IID_PPV_ARGS(&e)));
 int used=0;
 for(auto flow:{eRender,eCapture}){
 if(!(flags & (flow==eRender?1:2)))continue;
 ComPtr<IMMDeviceCollection> devices; OK(e->EnumAudioEndpoints(flow,DEVICE_STATE_ACTIVE,&devices));
 UINT n; OK(devices->GetCount(&n));
 for(UINT i=0;i<n;++i){
 ComPtr<IMMDevice> dev; OK(devices->Item(i,&dev));
 ComPtr<IAudioSessionManager2> sm; OK(dev->Activate(__uuidof(IAudioSessionManager2),CLSCTX_ALL,nullptr,(void**)sm.GetAddressOf()));
 ComPtr<IAudioSessionEnumerator> list;OK(sm->GetSessionEnumerator(&list));
 int count;OK(list->GetCount(&count));
 for(int j=0;j<count;j++){
 ComPtr<IAudioSessionControl> a;OK(list->GetSession(j,&a));AudioSessionState s;OK(a->GetState(&s));
 if(s!=AudioSessionStateActive)continue;
 ComPtr<IAudioSessionControl2> b;OK(a.As(&b));DWORD pid=0;if(b->GetProcessId(&pid)!=S_OK)return -1;
 if(used>=cap)return -1;ids[used++]=pid;
 }
 }
 }
 return used;
}
extern "C" __declspec(dllexport) int Gpu(int* temp){
 static HMODULE lib=LoadLibraryExW(L"nvml.dll",NULL,LOAD_LIBRARY_SEARCH_SYSTEM32);
 if(!lib)return -1;
 static auto init=(int(*)())GetProcAddress(lib,"nvmlInit_v2");
 static auto device=(int(*)(int,void**))GetProcAddress(lib,"nvmlDeviceGetHandleByIndex_v2");
 static auto temperature=(int(*)(void*,int,int*))GetProcAddress(lib,"nvmlDeviceGetTemperature");
 static auto util=(int(*)(void*,int*))GetProcAddress(lib,"nvmlDeviceGetUtilizationRates");
 static int status=init?init():-1;void* gpu;int u[2];
 if(status||!device||!temperature||!util||device(0,&gpu)||temperature(gpu,0,temp)||util(gpu,u))return -1;return u[0];
}
extern "C" __declspec(dllexport) int Stats(double* ram){
 MEMORYSTATUSEX m={sizeof(m)};GlobalMemoryStatusEx(&m);ram[0]=m.ullAvailPhys/1073741824.;ram[1]=m.ullTotalPhys/1073741824.;
 static ULONGLONG prev=0,pi=0;ULARGE_INTEGER a,b,c;GetSystemTimes((FILETIME*)&a,(FILETIME*)&b,(FILETIME*)&c);
 auto t=b.QuadPart+c.QuadPart;int pct=t>prev?int(100.-100.*(a.QuadPart-pi)/(t-prev)):0;prev=t;pi=a.QuadPart;return pct;
}

#include <evntrace.h>
#include <evntcons.h>
#pragma comment(lib,"advapi32.lib")
struct Stats813 {
 double sum,slow,ratio; unsigned long long total,stride,bins[100002]; double excess;
 void add(double ticks,double* samples,int& used,int cap){
 double ms=ticks*ratio;sum+=ms;if(ms>50)slow++;
 unsigned bin=ms>=1000.005?100001:(unsigned)(ms*100+.5);
 bins[bin]++;if(bin==100001)excess+=ms;
 if(total%stride==0){
 if(used==cap){for(int j=0;j<cap/2;j++)samples[j]=samples[j*2];used/=2;stride*=2;}
 if(total%stride==0)samples[used++]=ticks;
 }++total;}
 void finish(double* out){
 out[0]=(double)total;out[1]=sum;out[2]=slow;
 unsigned long long count=0,target=(total+99)/100;double tail=0;
 for(int k=100001;k>=0;k--){if(!bins[k])continue;
 double value=k==100001?excess/bins[k]:k*.01;
 if(count<target)tail+=value*(bins[k]<target-count?bins[k]:target-count);
 count+=bins[k];if(count>total/100){out[3]=value;break;}}
 out[4]=target?tail/target:0;out[5]=(double)stride;}
};
struct Capture { EVENT_TRACE_PROPERTIES props; WCHAR name[80]; DWORD pid; LONG frames; LONGLONG prev; double *gaps; int capacity; int used; bool live; Stats813* stats; };
static SRWLOCK gate=SRWLOCK_INIT;
static double ring6[4096];static unsigned pos6,count6;static ULONGLONG updated6;
static double ratio6;
static double interval62[32768];static int num62=0;
extern "C" __declspec(dllexport) int Sample62(double* dest,int cap){
 AcquireSRWLockExclusive(&gate);int n=num62;
 if(n<=cap && n<=32768)memcpy(dest,interval62,n*sizeof(double));else n=-1;
 num62=0;ReleaseSRWLockExclusive(&gate);return n;}
static HANDLE cancel81=CreateEventW(nullptr,TRUE,FALSE,nullptr);
extern "C" __declspec(dllexport) void ResetBench(){ResetEvent(cancel81);}
extern "C" __declspec(dllexport) void StopBench(){SetEvent(cancel81);}
static HANDLE stop6=CreateEventW(nullptr,TRUE,FALSE,nullptr);
extern "C" __declspec(dllexport) void EndLive(){SetEvent(stop6);}
extern "C" __declspec(dllexport) void PrepareLive(){ResetEvent(stop6);AcquireSRWLockExclusive(&gate);num62=pos6=count6=0;ReleaseSRWLockExclusive(&gate);}
extern "C" __declspec(dllexport) int ReadLive(double* dest,int cap){
 AcquireSRWLockShared(&gate);int n=0;double sum=0;
 if(GetTickCount64()-updated6<2600)while(n<cap && n<(int)count6 && sum<2500){double v=ring6[(pos6-1-n)&4095];sum+=v;dest[n++]=v;}
 ReleaseSRWLockShared(&gate);return n;}
static GUID dxgi={0xca11c036,0x0102,0x4a2d,{0xa6,0xad,0xf0,0x3c,0xfe,0xd5,0xd3,0xc9}};
static void WINAPI Present(EVENT_RECORD* e){
 auto c=(Capture*)e->UserContext;
 if(e->EventHeader.ProcessId==c->pid && e->EventHeader.EventDescriptor.Id==42 && IsEqualGUID(e->EventHeader.ProviderId,dxgi)){ if(!c->stats)InterlockedIncrement(&c->frames); auto time=e->EventHeader.TimeStamp.QuadPart; if(c->live && c->prev && time>c->prev){AcquireSRWLockExclusive(&gate);ring6[pos6++ & 4095]=(time-c->prev)*ratio6;if(num62<32768)interval62[num62++]=(time-c->prev)*ratio6;if(count6<4096)count6++;updated6=GetTickCount64();ReleaseSRWLockExclusive(&gate);}else if(!c->live && c->prev && time>c->prev && c->used<=c->capacity){if(c->stats)c->stats->add((double)(time-c->prev),c->gaps,c->used,c->capacity);else {if(c->used<c->capacity)c->gaps[c->used]=(double)(time-c->prev);++c->used;}}c->prev=time;}
}
static DWORD WINAPI Reader(void* trace){ProcessTrace((TRACEHANDLE*)trace,1,nullptr,nullptr);return 0;}
static int runTrace(DWORD pid,double* gaps,int* used,int seconds,bool live,int capacity=0,Stats813* stats=nullptr){ if((!stats&&seconds<1)||seconds>3600)return -1;
 Capture c={}; c.stats=stats;c.capacity=capacity;c.pid=pid;c.live=live;if(live){LARGE_INTEGER f;QueryPerformanceFrequency(&f);ratio6=1000.0/f.QuadPart;}c.gaps=gaps;auto& p=c.props;p.Wnode.BufferSize=offsetof(Capture,pid);p.Wnode.Flags=WNODE_FLAG_TRACED_GUID;p.Wnode.ClientContext=1;
 p.LogFileMode=EVENT_TRACE_REAL_TIME_MODE;p.LoggerNameOffset=sizeof(p);p.FlushTimer=1;
 WCHAR name[80];swprintf_s(name,live?L"FrameShiftLive_%lu":L"RyzenPanel_%lu",GetCurrentProcessId());
 TRACEHANDLE h=0;if(StartTraceW(&h,name,&p))return -1;
 EVENT_TRACE_LOGFILEW log={};log.LoggerName=name;log.ProcessTraceMode=PROCESS_TRACE_MODE_RAW_TIMESTAMP|PROCESS_TRACE_MODE_EVENT_RECORD|PROCESS_TRACE_MODE_REAL_TIME;log.EventRecordCallback=Present;log.Context=&c;
 TRACEHANDLE trace=OpenTraceW(&log);
 EVENT_FILTER_DESCRIPTOR filter={(ULONGLONG)&pid,sizeof(pid),EVENT_FILTER_TYPE_PID};
 ENABLE_TRACE_PARAMETERS ep={};ep.Version=ENABLE_TRACE_PARAMETERS_VERSION_2;ep.EnableFilterDesc=&filter;ep.FilterDescCount=1;
 HANDLE thread=nullptr;
 if(trace!=INVALID_PROCESSTRACE_HANDLE && !EnableTraceEx2(h,&dxgi,EVENT_CONTROL_CODE_ENABLE_PROVIDER,TRACE_LEVEL_VERBOSE,2,0,1000,&ep)){
 thread=CreateThread(nullptr,0,Reader,&trace,0,nullptr);if(thread){if(live)WaitForSingleObject(stop6,INFINITE);else WaitForSingleObject(cancel81,stats?INFINITE:seconds*1000);}
 }
 ControlTraceW(h,name,&p,EVENT_TRACE_CONTROL_STOP);
 if(thread){WaitForSingleObject(thread,INFINITE);CloseHandle(thread);}
 if(trace!=INVALID_PROCESSTRACE_HANDLE)CloseTrace(trace);
 if(!live&&c.used>capacity){*used=0;return -812;} LARGE_INTEGER freq; QueryPerformanceFrequency(&freq);for(int i=0;i<c.used;i++)gaps[i]*=1000.0/freq.QuadPart; *used=c.used;return thread?c.frames:-1;
}






extern "C" __declspec(dllexport) void Extra(double* values){
 static HMODULE lib=GetModuleHandleW(L"nvml.dll");if(!lib)return;
 static auto device=(int(*)(int,void**))GetProcAddress(lib,"nvmlDeviceGetHandleByIndex_v2");
 static auto memory=(int(*)(void*,unsigned long long*))GetProcAddress(lib,"nvmlDeviceGetMemoryInfo");
 static auto power=(int(*)(void*,unsigned*))GetProcAddress(lib,"nvmlDeviceGetPowerUsage");
 void* gpu;unsigned long long m[3];unsigned p;
 if(!device||device(0,&gpu))return;
 if(memory&&!memory(gpu,m)){values[0]=m[2]/1073741824.;values[1]=m[0]/1073741824.;}
 if(power&&!power(gpu,&p))values[2]=p/1000.;
}
extern "C" __declspec(dllexport) int Measure812(DWORD pid,double* gaps,int* used,int seconds,int cap){return runTrace(pid,gaps,used,seconds,false,cap);}
extern "C" __declspec(dllexport) int Manual813(DWORD pid,double* gaps,int* used,int cap,double* out){
 if(!gaps||!used||!out||cap<2||cap%2)return -1;
 auto st=(Stats813*)HeapAlloc(GetProcessHeap(),HEAP_ZERO_MEMORY,sizeof(Stats813));if(!st)return -1;
 LARGE_INTEGER f;QueryPerformanceFrequency(&f);st->ratio=1000.0/f.QuadPart;st->stride=1;
 int result=runTrace(pid,gaps,used,0,false,cap,st);st->finish(out);HeapFree(GetProcessHeap(),0,st);return result;
}
extern "C" __declspec(dllexport) int Live6(DWORD pid){int n;return runTrace(pid,nullptr,&n,1,true);}
