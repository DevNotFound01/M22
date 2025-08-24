// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPetAttrRefinePacket : IMessage<CGPetAttrRefinePacket>
    {
        private static readonly MessageParser<CGPetAttrRefinePacket> _parser = new MessageParser<CGPetAttrRefinePacket>(() => new CGPetAttrRefinePacket());
        
        public static MessageParser<CGPetAttrRefinePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPetAttrRefinePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        public CGPetAttrRefinePacket Clone() { return new CGPetAttrRefinePacket(this); }

        public CGPetAttrRefinePacket(CGPetAttrRefinePacket other) : this()
        {
            index_ = other.index_;
        }

        public override bool Equals(object other) { return Equals(other as CGPetAttrRefinePacket); }
        
        public bool Equals(CGPetAttrRefinePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPetAttrRefinePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
