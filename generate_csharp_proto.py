#!/usr/bin/env python3
"""
Unity C# Protobuf Generator
Bu script proto dosyalarını analiz ederek Unity için C# sınıfları oluşturur.
"""

import os
import re
from typing import List, Dict, Tuple

class ProtoToCSharpGenerator:
    def __init__(self, proto_dir: str, output_dir: str):
        self.proto_dir = proto_dir
        self.output_dir = output_dir
        self.messages = {}
        self.enums = {}
        
    def parse_proto_file(self, file_path: str) -> Dict:
        """Proto dosyasını parse eder"""
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        # Package name extract
        package_match = re.search(r'package\s+([^;]+);', content)
        package = package_match.group(1) if package_match else ""
        
        # Messages extract
        messages = self.extract_messages(content)
        enums = self.extract_enums(content)
        
        return {
            'package': package,
            'messages': messages,
            'enums': enums,
            'content': content
        }
    
    def extract_messages(self, content: str) -> List[Dict]:
        """Message definitions extract eder"""
        messages = []
        
        # Message pattern: message MessageName { ... }
        pattern = r'message\s+(\w+)\s*\{([^{}]*(?:\{[^{}]*\}[^{}]*)*)\}'
        
        for match in re.finditer(pattern, content, re.DOTALL):
            message_name = match.group(1)
            message_body = match.group(2)
            
            fields = self.extract_fields(message_body)
            
            messages.append({
                'name': message_name,
                'fields': fields
            })
        
        return messages
    
    def extract_fields(self, message_body: str) -> List[Dict]:
        """Message field'larını extract eder"""
        fields = []
        
        # Field pattern: type name = number;
        field_pattern = r'(repeated\s+)?(\w+)\s+(\w+)\s*=\s*(\d+);'
        
        for match in re.finditer(field_pattern, message_body):
            is_repeated = match.group(1) is not None
            field_type = match.group(2)
            field_name = match.group(3)
            field_number = int(match.group(4))
            
            fields.append({
                'type': field_type,
                'name': field_name,
                'number': field_number,
                'repeated': is_repeated
            })
        
        return fields
    
    def extract_enums(self, content: str) -> List[Dict]:
        """Enum definitions extract eder"""
        enums = []
        
        pattern = r'enum\s+(\w+)\s*\{([^}]+)\}'
        
        for match in re.finditer(pattern, content, re.DOTALL):
            enum_name = match.group(1)
            enum_body = match.group(2)
            
            values = []
            value_pattern = r'(\w+)\s*=\s*(\d+);'
            
            for value_match in re.finditer(value_pattern, enum_body):
                values.append({
                    'name': value_match.group(1),
                    'value': int(value_match.group(2))
                })
            
            enums.append({
                'name': enum_name,
                'values': values
            })
        
        return enums
    
    def proto_type_to_csharp(self, proto_type: str, is_repeated: bool = False) -> str:
        """Proto tipi C# tipine çevirir"""
        type_map = {
            'int32': 'int',
            'sint32': 'int', 
            'uint32': 'uint',
            'int64': 'long',
            'uint64': 'ulong',
            'bool': 'bool',
            'string': 'string',
            'bytes': 'Google.Protobuf.ByteString',
            'float': 'float',
            'double': 'double'
        }
        
        csharp_type = type_map.get(proto_type, proto_type)
        
        if is_repeated:
            return f"Google.Protobuf.Collections.RepeatedField<{csharp_type}>"
        
        return csharp_type
    
    def generate_csharp_message(self, message: Dict, package: str) -> str:
        """C# message sınıfı oluşturur"""
        class_name = message['name']
        
        csharp_code = f"""// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace {package}
{{
    public sealed partial class {class_name} : IMessage<{class_name}>
    {{
        private static readonly MessageParser<{class_name}> _parser = new MessageParser<{class_name}>(() => new {class_name}());
        
        public static MessageParser<{class_name}> Parser {{ get {{ return _parser; }} }}
        
        public static MessageDescriptor Descriptor {{ get {{ throw new NotImplementedException(); }} }}
        
        MessageDescriptor IMessage.Descriptor {{ get {{ return Descriptor; }} }}
        
"""
        
        # Constructor
        csharp_code += f"        public {class_name}() {{ OnConstruction(); }}\n\n"
        csharp_code += "        partial void OnConstruction();\n\n"
        
        # Fields and Properties
        for field in message['fields']:
            field_type = self.proto_type_to_csharp(field['type'], field['repeated'])
            field_name = field['name']
            property_name = self.snake_to_pascal_case(field_name)
            
            if field['repeated']:
                csharp_code += f"        private readonly {field_type} {field_name}_ = new {field_type}();\n"
                csharp_code += f"        public {field_type} {property_name} {{ get {{ return {field_name}_; }} }}\n\n"
            else:
                csharp_code += f"        private {field_type} {field_name}_;\n"
                csharp_code += f"        public {field_type} {property_name}\n"
                csharp_code += "        {\n"
                csharp_code += f"            get {{ return {field_name}_; }}\n"
                csharp_code += f"            set {{ {field_name}_ = value; }}\n"
                csharp_code += "        }\n\n"
        
        # Clone method
        csharp_code += f"        public {class_name} Clone() {{ return new {class_name}(this); }}\n\n"
        
        # Copy constructor
        csharp_code += f"        public {class_name}({class_name} other) : this()\n"
        csharp_code += "        {\n"
        for field in message['fields']:
            field_name = field['name']
            if field['repeated']:
                csharp_code += f"            {field_name}_.Add(other.{field_name}_);\n"
            else:
                csharp_code += f"            {field_name}_ = other.{field_name}_;\n"
        csharp_code += "        }\n\n"
        
        # Basic protobuf methods
        csharp_code += """        public override bool Equals(object other) { return Equals(other as """ + class_name + """); }
        
        public bool Equals(""" + class_name + """ other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(""" + class_name + """ other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
"""
        
        return csharp_code
    
    def snake_to_pascal_case(self, snake_str: str) -> str:
        """snake_case'i PascalCase'e çevirir"""
        components = snake_str.split('_')
        return ''.join(word.capitalize() for word in components)
    
    def generate_all_files(self):
        """Tüm proto dosyalarını işler"""
        os.makedirs(self.output_dir, exist_ok=True)
        
        proto_files = [f for f in os.listdir(self.proto_dir) if f.endswith('.proto')]
        
        for proto_file in proto_files:
            file_path = os.path.join(self.proto_dir, proto_file)
            print(f"Processing: {proto_file}")
            
            proto_data = self.parse_proto_file(file_path)
            
            # Her message için ayrı dosya oluştur
            for message in proto_data['messages']:
                csharp_code = self.generate_csharp_message(message, proto_data['package'])
                
                output_file = os.path.join(self.output_dir, f"{message['name']}.cs")
                with open(output_file, 'w', encoding='utf-8') as f:
                    f.write(csharp_code)
                
                print(f"  Generated: {message['name']}.cs")

def main():
    proto_dir = "/workspace/ProjectA-main/protobuf"
    output_dir = "/workspace/Unity_Generated_Scripts"
    
    generator = ProtoToCSharpGenerator(proto_dir, output_dir)
    generator.generate_all_files()
    
    print(f"\nC# files generated in: {output_dir}")
    print("\nNext steps:")
    print("1. Copy generated files to Unity project Assets/Scripts/Network/Generated/")
    print("2. Install Google.Protobuf package in Unity")
    print("3. Use the NetworkClient implementation provided in the guide")

if __name__ == "__main__":
    main()