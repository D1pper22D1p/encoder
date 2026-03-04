#define ENCODER_EXPORTS
#include "Encodin.h"
#include <cstring>
#include <ctime>
#include <random>

extern "C" {
    ENCODER_API void Encode(unsigned char* buffer, int length, char* outKey) {

        const char* charset = "abcdefghijklmnopqrstuvwxyz0123456789";
        for(int i = 0; i < 16; i++){
            outKey[i] = charset[rand() % 36];
        }

        outKey[16] = '\0';

        for(int i = 0; i < length; i++){
            buffer[i] ^= outKey[i % 16];

            buffer[i] = ~buffer[i];

            buffer[i] ^= (unsigned char)(i % 256);
        }
    }
}