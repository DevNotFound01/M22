// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionSearchItemsPacket : IMessage<GGAuctionSearchItemsPacket>
    {
        private static readonly MessageParser<GGAuctionSearchItemsPacket> _parser = new MessageParser<GGAuctionSearchItemsPacket>(() => new GGAuctionSearchItemsPacket());
        
        public static MessageParser<GGAuctionSearchItemsPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionSearchItemsPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint page_;
        public uint Page
        {
            get { return page_; }
            set { page_ = value; }
        }

        private uint language_;
        public uint Language
        {
            get { return language_; }
            set { language_ = value; }
        }

        private TDataAuctionSearch options_;
        public TDataAuctionSearch Options
        {
            get { return options_; }
            set { options_ = value; }
        }

        public GGAuctionSearchItemsPacket Clone() { return new GGAuctionSearchItemsPacket(this); }

        public GGAuctionSearchItemsPacket(GGAuctionSearchItemsPacket other) : this()
        {
            pid_ = other.pid_;
            page_ = other.page_;
            language_ = other.language_;
            options_ = other.options_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionSearchItemsPacket); }
        
        public bool Equals(GGAuctionSearchItemsPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionSearchItemsPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
