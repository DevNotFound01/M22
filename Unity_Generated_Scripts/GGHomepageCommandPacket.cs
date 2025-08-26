// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGHomepageCommandPacket : IMessage<GGHomepageCommandPacket>
    {
        private static readonly MessageParser<GGHomepageCommandPacket> _parser = new MessageParser<GGHomepageCommandPacket>(() => new GGHomepageCommandPacket());
        
        public static MessageParser<GGHomepageCommandPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGHomepageCommandPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString command_;
        public Google.Protobuf.ByteString Command
        {
            get { return command_; }
            set { command_ = value; }
        }

        public GGHomepageCommandPacket Clone() { return new GGHomepageCommandPacket(this); }

        public GGHomepageCommandPacket(GGHomepageCommandPacket other) : this()
        {
            command_ = other.command_;
        }

        public override bool Equals(object other) { return Equals(other as GGHomepageCommandPacket); }
        
        public bool Equals(GGHomepageCommandPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGHomepageCommandPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
