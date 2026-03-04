#pragma once
#ifdef ENCODER_EXPORTS
    #define ENCODER_API __declspec(dllexport)
#else
    #define ENCODER_API __declspec(dllimport)
#endif

extern "C" {
    ENCODER_API void Encode(unsigned char* buffer, int length, char* outKey);
}