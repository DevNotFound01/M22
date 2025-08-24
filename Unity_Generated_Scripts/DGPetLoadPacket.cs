// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGPetLoadPacket : IMessage<DGPetLoadPacket>
    {
        private static readonly MessageParser<DGPetLoadPacket> _parser = new MessageParser<DGPetLoadPacket>(() => new DGPetLoadPacket());
        
        public static MessageParser<DGPetLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGPetLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TPetAdvancedTable> pets_ = new Google.Protobuf.Collections.RepeatedField<TPetAdvancedTable>();
        public Google.Protobuf.Collections.RepeatedField<TPetAdvancedTable> Pets { get { return pets_; } }

        public DGPetLoadPacket Clone() { return new DGPetLoadPacket(this); }

        public DGPetLoadPacket(DGPetLoadPacket other) : this()
        {
            pets_.Add(other.pets_);
        }

        public override bool Equals(object other) { return Equals(other as DGPetLoadPacket); }
        
        public bool Equals(DGPetLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGPetLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
