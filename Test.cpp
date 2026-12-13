#include <windows.h>
#include <d3d11.h>
#include <stdio.h>
#pragma comment(lib,"d3d11.lib")
extern "C" __declspec(dllimport) int Measure53(DWORD,double*,int*,int);
DWORD WINAPI Test(void*){static double gaps[1200000];int n=0;int frames=Measure53(GetCurrentProcessId(),gaps,&n,2);printf("frames=%d gaps=%d ms=%.2f\n",frames,n,gaps[5]);return 0;}
int main(){
auto w=CreateWindowW(L"STATIC",L"test",WS_POPUP,0,0,100,100,0,0,GetModuleHandle(NULL),0);
DXGI_SWAP_CHAIN_DESC d={};d.BufferDesc.Width=100;d.BufferDesc.Height=100;d.BufferDesc.Format=DXGI_FORMAT_R8G8B8A8_UNORM;d.BufferCount=1;d.BufferUsage=DXGI_USAGE_RENDER_TARGET_OUTPUT;d.Windowed=TRUE;d.OutputWindow=w;d.SampleDesc.Count=1;
IDXGISwapChain* sc;ID3D11Device* dev;ID3D11DeviceContext* ctx;
if(FAILED(D3D11CreateDeviceAndSwapChain(0,D3D_DRIVER_TYPE_HARDWARE,0,0,0,0,D3D11_SDK_VERSION,&d,&sc,&dev,0,&ctx)))return 1;
HANDLE th=CreateThread(0,0,Test,0,0,0);Sleep(400);
for(int i=0;i<150;i++){sc->Present(0,0);Sleep(14);}
WaitForSingleObject(th,14000);
}



