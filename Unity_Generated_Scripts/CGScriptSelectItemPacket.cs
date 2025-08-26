// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGScriptSelectItemPacket : IMessage<CGScriptSelectItemPacket>
    {
        private static readonly MessageParser<CGScriptSelectItemPacket> _parser = new MessageParser<CGScriptSelectItemPacket>(() => new CGScriptSelectItemPacket());
        
        public static MessageParser<CGScriptSelectItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGScriptSelectItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint selection_;
        public uint Selection
        {
            get { return selection_; }
            set { selection_ = value; }
        }

        public CGScriptSelectItemPacket Clone() { return new CGScriptSelectItemPacket(this); }

        public CGScriptSelectItemPacket(CGScriptSelectItemPacket other) : this()
        {
            selection_ = other.selection_;
        }

        public override bool Equals(object other) { return Equals(other as CGScriptSelectItemPacket); }
        
        public bool Equals(CGScriptSelectItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGScriptSelectItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
