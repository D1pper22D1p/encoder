cmake_minimum_required(VERSION 3.10)
project(Encoder VERSION 1.0)

set(CMAKE_CXX_STANDARD 17)

add_library(Encoder SHARED encoder.cpp)

set(CSHARP_BIN_DIR "${CMAKE_SOURCE_DIR}/../src_csharp/bin/Debug/net10.0")

add_custom_command(TARGET Encoder POST_BUILD
    COMMAND ${CMAKE_COMMAND} -E copy 
    "$<TARGET_FILE:Encoder>" 
    "${CSHARP_BIN_DIR}/Encoder.dll")

target_compile_definitions(Encoder PRIVATE ENCODER_API)