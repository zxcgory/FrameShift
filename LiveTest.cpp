#include <windows.h>
#include <d3d11.h>
#include <stdio.h>
#pragma comment(lib,"d3d11.lib")
extern "C" __declspec(dllimport) int Measure53(DWORD,double*,int*,int);
extern "C" __declspec(dllimport) int Sample62(double*,int);
static int passed=0;
DWORD WINAPI Test(void*){for(int j=0;j<2;j++){static double gaps[1200000];int n=0;int frames=Measure53(GetCurrentProcessId(),gaps,&n,2);printf("frames=%d gaps=%d ms=%.2f\n",frames,n,gaps[5]);if(n>=30)passed++;}return 0;}
extern "C" __declspec(dllimport) int Live6(DWORD);
extern "C" __declspec(dllimport) void EndLive();
extern "C" __declspec(dllimport) void PrepareLive();
extern "C" __declspec(dllimport) int ReadLive(double*,int);
DWORD WINAPI LiveThread(void*){printf("live frames=%d\n",Live6(GetCurrentProcessId()));return 0;}
int main(){
auto w=CreateWindowW(L"STATIC",L"test",WS_POPUP,0,0,100,100,0,0,GetModuleHandle(NULL),0);
DXGI_SWAP_CHAIN_DESC d={};d.BufferDesc.Width=100;d.BufferDesc.Height=100;d.BufferDesc.Format=DXGI_FORMAT_R8G8B8A8_UNORM;d.BufferCount=1;d.BufferUsage=DXGI_USAGE_RENDER_TARGET_OUTPUT;d.Windowed=TRUE;d.OutputWindow=w;d.SampleDesc.Count=1;
IDXGISwapChain* sc;ID3D11Device* dev;ID3D11DeviceContext* ctx;
if(FAILED(D3D11CreateDeviceAndSwapChain(0,D3D_DRIVER_TYPE_HARDWARE,0,0,0,0,D3D11_SDK_VERSION,&d,&sc,&dev,0,&ctx)))return 1;
PrepareLive();HANDLE lt=CreateThread(0,0,LiveThread,0,0,0);HANDLE th=CreateThread(0,0,Test,0,0,0);Sleep(400);
for(int i=0;i<350;i++){sc->Present(0,0);Sleep(14);}
double a[4096];int n=ReadLive(a,4096);printf("rolling=%d ms=%.2f\n",n,n?a[0]:0);EndLive();WaitForSingleObject(lt,4000);WaitForSingleObject(th,14000);
static double t[32768];int total=Sample62(t,32768),remaining=Sample62(t,32768);printf("timeline=%d remaining=%d passed=%d\n",total,remaining,passed);return total>=300&&remaining==0&&passed==2?0:2;
}




