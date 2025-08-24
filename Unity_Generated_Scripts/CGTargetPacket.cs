// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGTargetPacket : IMessage<CGTargetPacket>
    {
        private static readonly MessageParser<CGTargetPacket> _parser = new MessageParser<CGTargetPacket>(() => new CGTargetPacket());
        
        public static MessageParser<CGTargetPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGTargetPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public CGTargetPacket Clone() { return new CGTargetPacket(this); }

        public CGTargetPacket(CGTargetPacket other) : this()
        {
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as CGTargetPacket); }
        
        public bool Equals(CGTargetPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGTargetPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
