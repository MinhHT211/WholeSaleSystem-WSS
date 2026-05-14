# ts-proto: https://github.com/stephenh/ts-proto
#PROTOS_GEN_TS_PATH=".\node_modules\.bin\protoc-gen-ts_proto.cmd"
#

# proto macOS
#PROTOS_GEN_TS_PATH="node_modules/.bin/protoc-gen-ts"

# grpc.io: https://github.com/grpc/grpc-web
PROTOS_GEN_TS_PATH=".\node_modules\.bin\protoc-gen-ts.cmd"
PROTOS_OUT_DIR="./src/app/core/grpc-api"
PROTO_SRC_DIR="../Protos"

rm -rf ${PROTOS_OUT_DIR}
mkdir -p ${PROTOS_OUT_DIR}

find "${PROTO_SRC_DIR}" -path "${PROTO_SRC_DIR}/internal-apis" -prune -o -type f -name "*.proto" -print | while read -r file; do
	# grpc.io: https://github.com/grpc/grpc-web
	# protoc --plugin="protoc-gen-ts=${PROTOS_GEN_TS_PATH}" \
	#	   --js_out="import_style=commonjs,binary:${PROTOS_OUT_DIR}" \
	#	   --grpc-web_out="import_style=typescript,mode=grpcwebtext:${PROTOS_OUT_DIR}" \
	#	   --proto_path="$(cd ../Protos; pwd)" ${file}; 

	# ts-proto: https://github.com/stephenh/ts-proto
	# protoc --plugin="protoc-gen-ts_proto=${PROTOS_GEN_TS_PATH}" \
	# --ts_proto_opt="outputClientImpl=grpc-web,returnObservable=true,stringEnums=true,addGrpcMetadata=true" \
	# --ts_proto_out="${PROTOS_OUT_DIR}" \
	# --proto_path="$(cd ../Protos; pwd)" ${file};

  # @protobuf-ts/plugin
  # --ts_opt=long_type_number: Ánh xạ các trường 64-bit sang kiểu number
  protoc \
    --plugin="protoc-gen-ts=${PROTOS_GEN_TS_PATH}" \
    --ts_out="long_type_number:${PROTOS_OUT_DIR}" \
	--ts_opt generate_dependencies \
    --proto_path="${PROTO_SRC_DIR}" \
    "${file}"
done
