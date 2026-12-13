#define UNICODE
#define _UNICODE
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <tlhelp32.h>
#include <cwchar>
using Submit=LONG(NTAPI*)(ULONG,void*,ULONG);
struct Merge {HANDLE event;SIZE_T pages;ULONG flags;};
static bool permitted(const wchar_t* name){
 HANDLE token=nullptr;TOKEN_PRIVILEGES tp={};tp.PrivilegeCount=1;
 if(!LookupPrivilegeValue(nullptr,name,&tp.Privileges[0].Luid)||!OpenProcessToken(GetCurrentProcess(),TOKEN_ADJUST_PRIVILEGES|TOKEN_QUERY,&token))return false;
 tp.Privileges[0].Attributes=SE_PRIVILEGE_ENABLED;
 SetLastError(ERROR_SUCCESS);
 bool ok=AdjustTokenPrivileges(token,FALSE,&tp,0,nullptr,nullptr)&&GetLastError()==ERROR_SUCCESS;
 CloseHandle(token);return ok;
}
static bool playing(){
 const wchar_t* games[]={L"cs2.exe",L"dota2.exe",L"TslGame.exe",L"r5apex_dx12.exe",L"deadlock.exe",L"VALORANT-Win64-Shipping.exe",L"RocketLeague.exe",L"DontScream-Win64-Shipping.exe"};
 auto h=CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS,0);if(h==INVALID_HANDLE_VALUE)return true;
 PROCESSENTRY32W e={};e.dwSize=sizeof(e);bool busy=true;
 if(Process32FirstW(h,&e)){busy=false;do{for(auto game:games)if(!_wcsicmp(game,e.szExeFile)){busy=true;break;}}while(!busy&&Process32NextW(h,&e));}
 CloseHandle(h);return busy;
}
static bool flushOS(){
 wchar_t dir[MAX_PATH]={};if(!GetWindowsDirectoryW(dir,MAX_PATH)||dir[1]!=L':')return false;
 wchar_t volume[]=L"\\\\.\\C:";volume[4]=dir[0];
 HANDLE h=CreateFileW(volume,GENERIC_WRITE,FILE_SHARE_READ|FILE_SHARE_WRITE,nullptr,OPEN_EXISTING,0,nullptr);
 if(h==INVALID_HANDLE_VALUE)return false;
 bool ok=!!FlushFileBuffers(h);CloseHandle(h);return ok;
}
static int perform(bool full,bool simulate){
 int result=0;
 Submit set=(Submit)GetProcAddress(GetModuleHandleW(L"ntdll.dll"),"NtSetSystemInformation");
 if(!set&&!simulate)return 0x201;
 bool memory=simulate||permitted(SE_PROF_SINGLE_PROCESS_NAME);
 bool cache=simulate||permitted(SE_INCREASE_QUOTA_NAME);
 auto list=[&](ULONG cmd){return simulate||(memory&&set(80,&cmd,sizeof(cmd))>=0);};
 if(!simulate&&playing())return 0x202;
 if(list(2))result|=1;
 if(simulate||(cache&&SetSystemFileCacheSize(SIZE_T(-1),SIZE_T(-1),0)))result|=2;
 if(simulate||flushOS())result|=128;
 if(full){
 if(!simulate&&playing())return 0x400|result;
 if(list(3))result|=16;
 if(list(4))result|=8;
 }
 if(list(5))result|=4;
 if(simulate||set(155,nullptr,0)>=0)result|=64;
 Merge m={};
 if(simulate||(memory&&set(130,&m,sizeof(m))>=0))result|=32;
 return 0x100|result;
}
int WINAPI wWinMain(HINSTANCE,HINSTANCE,LPWSTR args,int){
 if(!wcscmp(args,L"--verify"))return perform(false,true)==0x1e7&&perform(true,true)==0x1ff?0:1;
 if(wcscmp(args,L"--deep")&&wcscmp(args,L"--maximum"))return 0x203;
 if(playing())return 0x202;
 HANDLE gate=CreateMutexW(nullptr,TRUE,L"Local\\GameModeRamWorker");
 if(!gate||GetLastError()==ERROR_ALREADY_EXISTS)return 0x204;
 return perform(!wcscmp(args,L"--maximum"),false);
}
