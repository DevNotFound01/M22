// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGMessengerAddBlockByVIDPacket : IMessage<CGMessengerAddBlockByVIDPacket>
    {
        private static readonly MessageParser<CGMessengerAddBlockByVIDPacket> _parser = new MessageParser<CGMessengerAddBlockByVIDPacket>(() => new CGMessengerAddBlockByVIDPacket());
        
        public static MessageParser<CGMessengerAddBlockByVIDPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGMessengerAddBlockByVIDPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public CGMessengerAddBlockByVIDPacket Clone() { return new CGMessengerAddBlockByVIDPacket(this); }

        public CGMessengerAddBlockByVIDPacket(CGMessengerAddBlockByVIDPacket other) : this()
        {
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as CGMessengerAddBlockByVIDPacket); }
        
        public bool Equals(CGMessengerAddBlockByVIDPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGMessengerAddBlockByVIDPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
