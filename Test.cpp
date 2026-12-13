#include <windows.h>
#include <d3d11.h>
#include <stdio.h>
#pragma comment(lib,"d3d11.lib")
extern "C" __declspec(dllimport) int Manual813(DWORD,double*,int*,int,double*);
extern "C" __declspec(dllimport) void ResetBench();
extern "C" __declspec(dllimport) void StopBench();
DWORD WINAPI Test(void*){double gaps[32]={},stats[6]={};int n=0;int status=Manual813(GetCurrentProcessId(),gaps,&n,32,stats);
printf("status=%d frames=%.0f graph=%d stride=%.0f mean=%.2f p99=%.2f\n",status,stats[0],n,stats[5],stats[1]/stats[0],stats[3]);
return status<0||stats[0]<65||n>32||stats[5]<4||stats[3]<=0||stats[4]<=0;}
int main(){
auto w=CreateWindowW(L"STATIC",L"test",WS_POPUP,0,0,100,100,0,0,GetModuleHandle(NULL),0);
DXGI_SWAP_CHAIN_DESC d={};d.BufferDesc.Width=100;d.BufferDesc.Height=100;d.BufferDesc.Format=DXGI_FORMAT_R8G8B8A8_UNORM;d.BufferCount=1;d.BufferUsage=DXGI_USAGE_RENDER_TARGET_OUTPUT;d.Windowed=TRUE;d.OutputWindow=w;d.SampleDesc.Count=1;
IDXGISwapChain* sc;ID3D11Device* dev;ID3D11DeviceContext* ctx;
if(FAILED(D3D11CreateDeviceAndSwapChain(0,D3D_DRIVER_TYPE_HARDWARE,0,0,0,0,D3D11_SDK_VERSION,&d,&sc,&dev,0,&ctx)))return 1;
ResetBench();HANDLE th=CreateThread(0,0,Test,0,0,0);Sleep(400);
for(int i=0;i<150;i++){sc->Present(0,0);Sleep(14);}
StopBench();if(WaitForSingleObject(th,14000)!=0)return 2;DWORD code;GetExitCodeThread(th,&code);return code;
}



