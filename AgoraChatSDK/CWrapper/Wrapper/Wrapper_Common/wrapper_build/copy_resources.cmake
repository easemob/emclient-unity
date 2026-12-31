
# 打印环境变量
execute_process(COMMAND ${CMAKE_COMMAND} -E echo "RESOURCE_FILES: $ENV{RESOURCE_FILES}")
execute_process(COMMAND ${CMAKE_COMMAND} -E echo "TARGET_BUNDLE_DIR: $ENV{TARGET_BUNDLE_DIR}")

# 定义目标目录变量
set(TARGET_RESOURCES_DIR "$ENV{TARGET_BUNDLE_DIR}/Contents/Resources")
set(TARGET_RESOURCES_LIB_DIR "$ENV{TARGET_BUNDLE_DIR}/Contents/Resources/lib")
set(DEPEND_DIR "$ENV{EMCLIENT_LINUX_ABSOLUTE_PATH}/3rd_party/platform/darwin/depends_universal")

execute_process(COMMAND ${CMAKE_COMMAND} -E echo "DEPEND_DIR: ${DEPEND_DIR}")
execute_process(COMMAND ${CMAKE_COMMAND} -E echo "TARGET_RESOURCES_LIB_DIR: ${TARGET_RESOURCES_LIB_DIR}")

# 将环境变量转换为 CMake 列表
string(REPLACE " " ";" RESOURCE_FILES_LIST "$ENV{RESOURCE_FILES}")

# 循环处理资源文件
foreach(RESOURCE IN LISTS RESOURCE_FILES_LIST)
    execute_process(COMMAND ${CMAKE_COMMAND} -E echo "Processing resource: ${RESOURCE}")

    if("${RESOURCE}" MATCHES "${easemob}.framework")
        # 获取easemob.framework的路径
        string(REGEX REPLACE "/Versions/A/.*" "" FRAMEWORK_DIR "${RESOURCE}")
        file(TO_CMAKE_PATH "${FRAMEWORK_DIR}" FRAMEWORK_DIR)
        execute_process(COMMAND ${CMAKE_COMMAND} -E echo "easemob_universal framework root directory: ${FRAMEWORK_DIR}")

	# 查找并删除框架目录中的所有软链接
	execute_process(
    		COMMAND find ${FRAMEWORK_DIR} -type l -exec rm -f {} +
    		RESULT_VARIABLE result
    		OUTPUT_VARIABLE output
    		ERROR_VARIABLE error
	)

	# 将easemob.framework拷贝到指定目录
	file(COPY "${FRAMEWORK_DIR}" DESTINATION "${TARGET_RESOURCES_DIR}")

    elseif(IS_DIRECTORY ${RESOURCE})
        execute_process(COMMAND ${CMAKE_COMMAND} -E echo "Copying directory: ${RESOURCE}")
	file(COPY "${RESOURCE}" DESTINATION "${TARGET_RESOURCES_DIR}")

    else()
        execute_process(COMMAND ${CMAKE_COMMAND} -E echo "Copying file: ${RESOURCE}")
        execute_process(COMMAND ${CMAKE_COMMAND} -E copy "${RESOURCE}" "${TARGET_RESOURCES_DIR}")
    endif()
endforeach()

# 拷贝 5.x Desktop Bundle（来自 imsdk-deps-builder 2026.12.30.2+ OSS）动态库、aosl 与开源许可
if(DEFINED ENV{EMCLIENT_DEPENDENCY_ROOT} AND NOT "$ENV{EMCLIENT_DEPENDENCY_ROOT}" STREQUAL "")
    set(BUNDLE_DEPS_DIR "$ENV{EMCLIENT_DEPENDENCY_ROOT}")
    if(EXISTS "${BUNDLE_DEPS_DIR}/aosl.framework")
        file(COPY "${BUNDLE_DEPS_DIR}/aosl.framework" DESTINATION "${TARGET_RESOURCES_DIR}")
    endif()
    file(GLOB BUNDLE_DYLIBS "${BUNDLE_DEPS_DIR}/*.dylib")
    foreach(DYLIB_FILE IN LISTS BUNDLE_DYLIBS)
        file(COPY "${DYLIB_FILE}" DESTINATION "${TARGET_RESOURCES_DIR}")
    endforeach()
    if(EXISTS "${BUNDLE_DEPS_DIR}/licenses")
        file(COPY "${BUNDLE_DEPS_DIR}/licenses" DESTINATION "${TARGET_RESOURCES_DIR}")
    endif()
else()
    message(FATAL_ERROR "EMCLIENT_DEPENDENCY_ROOT must be set to copy 5.x third-party libraries and licenses")
endif()
