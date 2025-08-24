// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGScriptButtonPacket : IMessage<CGScriptButtonPacket>
    {
        private static readonly MessageParser<CGScriptButtonPacket> _parser = new MessageParser<CGScriptButtonPacket>(() => new CGScriptButtonPacket());
        
        public static MessageParser<CGScriptButtonPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGScriptButtonPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        public CGScriptButtonPacket Clone() { return new CGScriptButtonPacket(this); }

        public CGScriptButtonPacket(CGScriptButtonPacket other) : this()
        {
            index_ = other.index_;
        }

        public override bool Equals(object other) { return Equals(other as CGScriptButtonPacket); }
        
        public bool Equals(CGScriptButtonPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGScriptButtonPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
