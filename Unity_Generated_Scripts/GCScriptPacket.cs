// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCScriptPacket : IMessage<GCScriptPacket>
    {
        private static readonly MessageParser<GCScriptPacket> _parser = new MessageParser<GCScriptPacket>(() => new GCScriptPacket());
        
        public static MessageParser<GCScriptPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCScriptPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint skin_;
        public uint Skin
        {
            get { return skin_; }
            set { skin_ = value; }
        }

        private Google.Protobuf.ByteString script_;
        public Google.Protobuf.ByteString Script
        {
            get { return script_; }
            set { script_ = value; }
        }

        public GCScriptPacket Clone() { return new GCScriptPacket(this); }

        public GCScriptPacket(GCScriptPacket other) : this()
        {
            skin_ = other.skin_;
            script_ = other.script_;
        }

        public override bool Equals(object other) { return Equals(other as GCScriptPacket); }
        
        public bool Equals(GCScriptPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCScriptPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
