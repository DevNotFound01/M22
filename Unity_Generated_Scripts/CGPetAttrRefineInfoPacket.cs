// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPetAttrRefineInfoPacket : IMessage<CGPetAttrRefineInfoPacket>
    {
        private static readonly MessageParser<CGPetAttrRefineInfoPacket> _parser = new MessageParser<CGPetAttrRefineInfoPacket>(() => new CGPetAttrRefineInfoPacket());
        
        public static MessageParser<CGPetAttrRefineInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPetAttrRefineInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        public CGPetAttrRefineInfoPacket Clone() { return new CGPetAttrRefineInfoPacket(this); }

        public CGPetAttrRefineInfoPacket(CGPetAttrRefineInfoPacket other) : this()
        {
            index_ = other.index_;
        }

        public override bool Equals(object other) { return Equals(other as CGPetAttrRefineInfoPacket); }
        
        public bool Equals(CGPetAttrRefineInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPetAttrRefineInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
