// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGFishingPacket : IMessage<CGFishingPacket>
    {
        private static readonly MessageParser<CGFishingPacket> _parser = new MessageParser<CGFishingPacket>(() => new CGFishingPacket());
        
        public static MessageParser<CGFishingPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGFishingPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint dir_;
        public uint Dir
        {
            get { return dir_; }
            set { dir_ = value; }
        }

        public CGFishingPacket Clone() { return new CGFishingPacket(this); }

        public CGFishingPacket(CGFishingPacket other) : this()
        {
            dir_ = other.dir_;
        }

        public override bool Equals(object other) { return Equals(other as CGFishingPacket); }
        
        public bool Equals(CGFishingPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGFishingPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
